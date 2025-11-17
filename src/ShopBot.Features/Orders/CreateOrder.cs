using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Entities;
using ShopBot.Core.Enums;
using ShopBot.Core.Interfaces;
using ShopBot.Contracts.Orders;

namespace ShopBot.Features.Orders;

public static class CreateOrder
{
    // Command
    public record Command(
        string UserId,
        string ShippingAddress,
        string CustomerName,
        string CustomerPhone,
        string? CustomerNote,
        string PaymentMethod) : IRequest<Result<OrderDto>>;

    // Handler
    public class Handler : IRequestHandler<Command, Result<OrderDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public Handler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<OrderDto>> Handle(Command request, CancellationToken cancellationToken)
        {
            // Get user's cart
            var cart = await _unitOfWork.Carts.FirstOrDefaultAsync(c => c.UserId == request.UserId);
            if (cart == null || !cart.Items.Any())
                return Result.Failure<OrderDto>("سبد خرید شما خالی است.");

            // Validate stock for all items
            foreach (var item in cart.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product == null)
                    return Result.Failure<OrderDto>($"محصول {item.ProductName} یافت نشد.");
                
                if (product.Stock < item.Quantity)
                    return Result.Failure<OrderDto>($"موجودی محصول {item.ProductName} کافی نیست.");
            }

            // Create order
            var order = new Order
            {
                UserId = request.UserId,
                OrderNumber = GenerateOrderNumber(),
                Status = OrderStatus.Pending,
                TotalAmount = cart.TotalAmount,
                CustomerNote = request.CustomerNote,
                ShippingAddress = request.ShippingAddress,
                CustomerName = request.CustomerName,
                CustomerPhone = request.CustomerPhone,
                Items = cart.Items.Select(item => new OrderItem
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Size = item.Size,
                    Color = item.Color,
                    ImageUrl = item.ImageUrl
                }).ToList(),
                Payment = new Payment
                {
                    Amount = cart.TotalAmount,
                    Method = Enum.TryParse<PaymentMethod>(request.PaymentMethod, out var method) ? method : PaymentMethod.CashOnDelivery,
                    Status = PaymentStatus.Pending
                }
            };

            await _unitOfWork.Orders.AddAsync(order);

            // Update product stock
            foreach (var item in cart.Items)
            {
                var product = await _unitOfWork.Products.GetByIdAsync(item.ProductId);
                if (product != null)
                {
                    product.Stock -= item.Quantity;
                    await _unitOfWork.Products.UpdateAsync(product);
                }
            }

            // Clear cart
            cart.Items.Clear();
            await _unitOfWork.Carts.UpdateAsync(cart);

            return Result.Success(new OrderDto
            {
                Id = order.Id,
                OrderNumber = order.OrderNumber,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                CustomerName = order.CustomerName,
                CustomerPhone = order.CustomerPhone,
                ShippingAddress = order.ShippingAddress,
                CreatedAt = order.CreatedAt,
                Items = order.Items.Select(item => new OrderItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    TotalPrice = item.TotalPrice,
                    Size = item.Size,
                    Color = item.Color,
                    ImageUrl = item.ImageUrl
                }).ToList()
            });
        }

        private static string GenerateOrderNumber()
        {
            return $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..8].ToUpper()}";
        }
    }
}
