using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Interfaces;

namespace ShopBot.Features.Carts;

public static class RemoveFromCart
{
	public record Command(string UserId, string ProductId, string? Size = null, string? Color = null) : IRequest<Result>;

	public class Handler : IRequestHandler<Command, Result>
	{
		private readonly IUnitOfWork _unitOfWork;

		public Handler(IUnitOfWork unitOfWork)
		{
			_unitOfWork = unitOfWork;
		}

		public async Task<Result> Handle(Command request, CancellationToken cancellationToken)
		{
			var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId);
			if (cart == null)
				return Result.Success();

			var item = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId && i.Size == request.Size && i.Color == request.Color);
			if (item != null)
			{
				cart.Items.Remove(item);
				await _unitOfWork.Carts.UpdateAsync(cart);
			}

			return Result.Success();
		}
	}
}


