using Domain.Models.Models.Entities;

namespace Domain.Models.Logics;

public interface IOrderRepository
{
    Task<List<Order>> GetAll(CancellationToken ct);
}
