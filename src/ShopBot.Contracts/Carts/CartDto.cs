namespace ShopBot.Contracts.Carts;

public class CartDto
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public List<CartItemDto> Items { get; set; } = new();
    public decimal TotalAmount { get; set; }
    public int TotalItems { get; set; }
}

public class CartItemDto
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

public class AddToCartRequest
{
	public string ProductId { get; set; } = string.Empty;
	public int Quantity { get; set; } = 1;
	public string? Size { get; set; }
	public string? Color { get; set; }
}
