using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Attributes;
using ShopBot.Core.Enums;

namespace ShopBot.Core.Entities;

[BsonCollection("orders")]
public class Order : BaseEntity
{
    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [BsonElement("orderNumber")]
    public string OrderNumber { get; set; } = string.Empty;
    
    [BsonElement("status")]
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    
    [BsonElement("totalAmount")]
    public decimal TotalAmount { get; set; }
    
    [BsonElement("customerNote")]
    public string? CustomerNote { get; set; }
    
    [BsonElement("adminNote")]
    public string? AdminNote { get; set; }
    
    [BsonElement("shippedAt")]
    public DateTime? ShippedAt { get; set; }
    
    [BsonElement("deliveredAt")]
    public DateTime? DeliveredAt { get; set; }
    
    [BsonElement("trackingNumber")]
    public string? TrackingNumber { get; set; }
    
    // Shipping Information
    [BsonElement("shippingAddress")]
    public string ShippingAddress { get; set; } = string.Empty;
    
    [BsonElement("customerName")]
    public string CustomerName { get; set; } = string.Empty;
    
    [BsonElement("customerPhone")]
    public string CustomerPhone { get; set; } = string.Empty;
    
    [BsonElement("items")]
    public List<OrderItem> Items { get; set; } = new();
    
    [BsonElement("payment")]
    public Payment? Payment { get; set; }
}
