using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Interfaces;
using ShopBot.Contracts.Carts;

namespace ShopBot.Features.Carts;

public static class GetCart
{
	public record Query(string UserId) : IRequest<Result<CartDto>>;

	public class Handler : IRequestHandler<Query, Result<CartDto>>
	{
		private readonly IUnitOfWork _unitOfWork;

		public Handler(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<Result<CartDto>> Handle(Query request, CancellationToken cancellationToken)
		{
			var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId);
			if (cart == null)
			{
				return Result.Success(new CartDto
				{
					Id = string.Empty,
					UserId = request.UserId,
					Items = new List<CartItemDto>(),
					TotalAmount = 0,
					TotalItems = 0
				});
			}

			return Result.Success(new CartDto
			{
				Id = cart.Id,
				UserId = cart.UserId,
				Items = cart.Items.Select(i => new CartItemDto
				{
					ProductId = i.ProductId,
					ProductName = i.ProductName,
					Quantity = i.Quantity,
					UnitPrice = i.UnitPrice,
					TotalPrice = i.TotalPrice,
					Size = i.Size,
					Color = i.Color,
					ImageUrl = i.ImageUrl
				}).ToList(),
				TotalAmount = cart.TotalAmount,
				TotalItems = cart.TotalItems
			});
		}
	}
}


