using Domain.Models.Logics;
using Domain.Models.Models.Entities;
using Domain.Practice.Data;
using Microsoft.EntityFrameworkCore;

namespace Domain.Practice.Services;

internal class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _dbContext;

    public OrderRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<Order>> GetAll(CancellationToken ct)
    {
        var orders = await _dbContext.Orders.AsNoTracking().ToListAsync(ct);
        return orders;
    }
}
