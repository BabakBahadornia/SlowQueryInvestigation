using System.Data;
using Domain.Models.Models.Entities;
using Domain.Practice.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Domain.Practice;

public static class DevelopmentDatabaseInitialization
{
    public static async Task InitializeDevelopmentDatabaseAsync(
        this IServiceProvider services, CancellationToken cancellationToken)
    {
        await using var scope = services.CreateAsyncScope();
        var configuredOptions = scope.ServiceProvider.GetRequiredService<DbContextOptions<AppDbContext>>();
        var startupOptions = new DbContextOptionsBuilder<AppDbContext>(configuredOptions)
            .UseAsyncSeeding(SeedOrdersAsync)
            .Options;

        await using var dbContext = new AppDbContext(startupOptions);
        if (await dbContext.Database.CanConnectAsync(cancellationToken))
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
            return;
        }

        await MigrateWithDatabaseCreationLockAsync(dbContext, cancellationToken);
    }

    private static async Task MigrateWithDatabaseCreationLockAsync(
        AppDbContext dbContext, CancellationToken cancellationToken)
    {
        // EF takes its migration lock after the target database exists.
        var databaseConnection = (SqlConnection)dbContext.Database.GetDbConnection();
        var masterOptions = new SqlConnectionStringBuilder(databaseConnection.ConnectionString)
        {
            InitialCatalog = "master",
            AttachDBFilename = "",
            Pooling = false // Closing the session releases the creation lock.
        };

        await using var masterConnection = new SqlConnection(masterOptions.ConnectionString);
        await masterConnection.OpenAsync(cancellationToken);
        await using var command = masterConnection.CreateCommand();
        command.CommandText = """
            DECLARE @result int;
            EXEC @result = sys.sp_getapplock
                @Resource = @resource, @LockMode = N'Exclusive', @LockOwner = N'Session';
            SELECT @result;
            """;
        command.Parameters.Add("@resource", SqlDbType.NVarChar, 255).Value =
            $"SlowQueryInvestigation:CreateDatabase:{databaseConnection.Database.ToUpperInvariant()}";

        var lockResult = await command.ExecuteScalarAsync(cancellationToken);
        if (lockResult is not int result || result < 0)
            throw new InvalidOperationException($"Could not acquire the development database creation lock ({lockResult}).");

        // Another process may have created the database since the initial connection attempt.
        SqlConnection.ClearPool(databaseConnection);
        await dbContext.Database.MigrateAsync(cancellationToken);
    }

    private static async Task SeedOrdersAsync(
        AppDbContext dbContext, bool _, CancellationToken cancellationToken)
    {
        if (await dbContext.Orders.AnyAsync(cancellationToken))
            return;

        var firstOrderDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var orders = Enumerable.Range(0, 100).Select(index => new Order
        {
            CustomerId = index % 20 + 1,
            OrderDate = firstOrderDate.AddDays(index),
            TotalAmount = 19.95m + index * 3.17m
        });

        dbContext.Orders.AddRange(orders);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
