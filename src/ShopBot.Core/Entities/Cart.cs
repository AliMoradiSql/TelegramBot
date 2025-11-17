using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Attributes;

namespace ShopBot.Core.Entities;

[BsonCollection("carts")]
public class Cart : BaseEntity
{
    [BsonElement("userId")]
    public string UserId { get; set; } = string.Empty;
    
    [BsonElement("items")]
    public List<CartItem> Items { get; set; } = new();
    
    // Calculated properties
    [BsonIgnore]
    public decimal TotalAmount => Items.Sum(item => item.TotalPrice);
    
    [BsonIgnore]
    public int TotalItems => Items.Sum(item => item.Quantity);
}
