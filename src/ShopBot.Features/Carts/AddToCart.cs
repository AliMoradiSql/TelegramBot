using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Entities;
using ShopBot.Core.Interfaces;
using ShopBot.Contracts.Carts;

namespace ShopBot.Features.Carts;

public static class AddToCart
{
    // Command
    public record Command(
        string UserId, 
        string ProductId, 
        int Quantity = 1, 
        string? Size = null, 
        string? Color = null) : IRequest<Result<CartDto>>;

    // Handler
    public class Handler : IRequestHandler<Command, Result<CartDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public Handler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CartDto>> Handle(Command request, CancellationToken cancellationToken)
        {
            // Get or create cart
            var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId);
            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = request.UserId,
                    Items = new List<CartItem>()
                };
                await _unitOfWork.Carts.AddAsync(cart);
            }

            // Get product
            var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId);
            if (product == null)
                return Result.Failure<CartDto>("محصول مورد نظر یافت نشد.");

            if (!product.IsActive)
                return Result.Failure<CartDto>("محصول مورد نظر فعال نیست.");

            // Check stock
            if (product.Stock < request.Quantity)
                return Result.Failure<CartDto>("موجودی کافی نیست.");

            // Check if item already exists in cart
            var existingItem = cart.Items.FirstOrDefault(i => 
                i.ProductId == request.ProductId && 
                i.Size == request.Size && 
                i.Color == request.Color);

            if (existingItem != null)
            {
                existingItem.Quantity += request.Quantity;
                existingItem.UnitPrice = product.Price; // Update price
            }
            else
            {
                cart.Items.Add(new CartItem
                {
                    ProductId = product.Id,
                    ProductName = product.Name,
                    Quantity = request.Quantity,
                    UnitPrice = product.Price,
                    Size = request.Size,
                    Color = request.Color,
                    ImageUrl = product.ImageUrl ?? product.Images.FirstOrDefault(i => i.IsMain)?.ImageUrl
                });
            }

            await _unitOfWork.Carts.UpdateAsync(cart);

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
