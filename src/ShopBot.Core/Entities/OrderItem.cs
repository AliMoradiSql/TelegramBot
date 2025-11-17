using MongoDB.Bson.Serialization.Attributes;

namespace ShopBot.Core.Entities;

public class OrderItem
{
    [BsonElement("productId")]
    public string ProductId { get; set; } = string.Empty;
    
    [BsonElement("productName")]
    public string ProductName { get; set; } = string.Empty; // Snapshot at order time
    
    [BsonElement("quantity")]
    public int Quantity { get; set; }
    
    [BsonElement("unitPrice")]
    public decimal UnitPrice { get; set; }
    
    [BsonElement("size")]
    public string? Size { get; set; }
    
    [BsonElement("color")]
    public string? Color { get; set; }
    
    [BsonElement("imageUrl")]
    public string? ImageUrl { get; set; }
    
    // Calculated properties
    [BsonIgnore]
    public decimal TotalPrice => UnitPrice * Quantity;
}
