// using MediatR;
// using Microsoft.AspNetCore.Mvc;
// using ShopBot.Contracts.Orders;
// using ShopBot.Features.Orders;

namespace ShopBot.API.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class OrdersController : ControllerBase
// {
// 	private readonly IMediator _mediator;
//
// 	public OrdersController(IMediator mediator)
// 	{
// 		_mediator = mediator;
// 	}
//
// 	[HttpPost]
// 	public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request)
// 	{
// 		var result = await _mediator.Send(new CreateOrder.Command(
// 			request.UserId,
// 			request.ShippingAddress,
// 			request.CustomerName,
// 			request.CustomerPhone,
// 			request.CustomerNote,
// 			request.PaymentMethod
// 		));
//
// 		if (result.IsFailure) return BadRequest(result.Error);
// 		return Ok(result.Value);
// 	}
// }


