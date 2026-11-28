using ApplicationServices.Dtos;
using Domain.Models.Logics;
using MapsterMapper;
using MediatR;

namespace ApplicationServices.Queries;

internal sealed class GetOrdersQueryHandler : IRequestHandler<GetOrdersQuery, List<OrderDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMapper _mapper;

    public GetOrdersQueryHandler(IOrderRepository orderRepository, IMapper mapper)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
    }

    public async Task<List<OrderDto>> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _orderRepository.GetAll(cancellationToken);
        return _mapper.Map<List<OrderDto>>(orders);
    }
}
