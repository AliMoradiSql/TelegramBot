using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Attributes;

namespace ShopBot.Core.Entities;

[BsonCollection("categories")]
public class Category : BaseEntity
{
    [BsonElement("name")]
    public string Name { get; set; } = string.Empty;
    
    [BsonElement("description")]
    public string Description { get; set; } = string.Empty;
    
    [BsonElement("isActive")]
    public bool IsActive { get; set; } = true;
    
    [BsonElement("iconUrl")]
    public string? IconUrl { get; set; }
}
