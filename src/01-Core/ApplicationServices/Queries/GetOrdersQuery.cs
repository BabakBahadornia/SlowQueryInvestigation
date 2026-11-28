using ApplicationServices.Dtos;
using MediatR;

namespace ApplicationServices.Queries;

public class GetOrdersQuery: IRequest<List<OrderDto>>
{
}
