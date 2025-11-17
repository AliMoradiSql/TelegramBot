using MongoDB.Bson.Serialization.Attributes;

namespace ShopBot.Core.Entities;

public class ProductSize
{
    [BsonElement("size")]
    public string Size { get; set; } = string.Empty;
    
    [BsonElement("stock")]
    public int Stock { get; set; }
    
    [BsonElement("isAvailable")]
    public bool IsAvailable { get; set; } = true;
}
