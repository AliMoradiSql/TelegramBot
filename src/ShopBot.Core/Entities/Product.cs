using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Attributes;

namespace ShopBot.Core.Entities;

[BsonCollection("products")]
public class Product : BaseEntity
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;
    
    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;
    
    [BsonElement("price")]
    public decimal Price { get; set; }
    
    [BsonElement("stock")]
    public int Stock { get; set; }
    
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
    
    [BsonElement("imageUrl")]
    public string? ImageUrl { get; set; }
    
    [BsonElement("categoryId")]
    public string CategoryId { get; set; } = string.Empty;
    
    [BsonElement("images")]
    public List<ProductImage> Images { get; set; } = new();
    
    [BsonElement("sizes")]
    public List<ProductSize> Sizes { get; set; } = new();
}
