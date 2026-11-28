using Domain.Models.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Domain.Practice.Data;

internal class AppDbContext: DbContext
{
    public DbSet<Order> Orders { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());  
        base.OnModelCreating(modelBuilder);
    }
}
