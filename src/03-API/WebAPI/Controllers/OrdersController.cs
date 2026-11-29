using ApplicationServices.Dtos;
using ApplicationServices.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers;

[ApiController]
[Route("orders")]
public sealed class OrdersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<List<OrderDto>> Get(CancellationToken cancellationToken)
    {
        return sender.Send(new GetOrdersQuery(), cancellationToken);
    }
}
