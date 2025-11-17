namespace ShopBot.Contracts.Orders;

public class OrderDto
{
	public string Id { get; set; } = string.Empty;
	public string OrderNumber { get; set; } = string.Empty;
	public string Status { get; set; } = string.Empty;
	public decimal TotalAmount { get; set; }
	public string CustomerName { get; set; } = string.Empty;
	public string CustomerPhone { get; set; } = string.Empty;
	public string ShippingAddress { get; set; } = string.Empty;
	public DateTime CreatedAt { get; set; }
	public List<OrderItemDto> Items { get; set; } = new();
}

public class OrderItemDto
{
	public string ProductId { get; set; } = string.Empty;
	public string ProductName { get; set; } = string.Empty;
	public int Quantity { get; set; }
	public decimal UnitPrice { get; set; }
	public decimal TotalPrice { get; set; }
	public string? Size { get; set; }
	public string? Color { get; set; }
	public string? ImageUrl { get; set; }
}

public class CreateOrderRequest
{
	public string UserId { get; set; } = string.Empty;
	public string ShippingAddress { get; set; } = string.Empty;
	public string CustomerName { get; set; } = string.Empty;
	public string CustomerPhone { get; set; } = string.Empty;
	public string? CustomerNote { get; set; }
    public string PaymentMethod { get; set; } = "CashOnDelivery";
}


