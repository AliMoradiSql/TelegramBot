// using MediatR;
// using Microsoft.AspNetCore.Mvc;
// using ShopBot.Contracts.Carts;
// using ShopBot.Features.Carts;

namespace ShopBot.API.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class CartsController : ControllerBase
// {
// 	private readonly IMediator _mediator;
//
// 	public CartsController(IMediator mediator)
// 	{
// 		_mediator = mediator;
// 	}
//
// 	[HttpGet("{userId}")]
// 	public async Task<ActionResult<CartDto>> GetCart(string userId)
// 	{
// 		var result = await _mediator.Send(new GetCart.Query(userId));
// 		if (result.IsFailure) return BadRequest(result.Error);
// 		return Ok(result.Value);
// 	}
//
// 	[HttpPost("{userId}/items")] 
// 	public async Task<ActionResult<CartDto>> AddToCart(string userId, [FromBody] AddToCartRequest body)
// 	{
// 		var result = await _mediator.Send(new AddToCart.Command(userId, body.ProductId, body.Quantity, body.Size, body.Color));
// 		if (result.IsFailure) return BadRequest(result.Error);
// 		return Ok(result.Value);
// 	}
//
// 	[HttpDelete("{userId}/items/{productId}")]
// 	public async Task<IActionResult> RemoveItem(string userId, string productId, [FromQuery] string? size = null, [FromQuery] string? color = null)
// 	{
// 		var result = await _mediator.Send(new RemoveFromCart.Command(userId, productId, size, color));
// 		if (result.IsFailure) return BadRequest(result.Error);
// 		return NoContent();
// 	}
// }


