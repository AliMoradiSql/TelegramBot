using MongoDB.Bson.Serialization.Attributes;

namespace ShopBot.Core.Entities;

public class ProductImage
{
    [BsonElement("imageUrl")]
    public string ImageUrl { get; set; } = string.Empty;
    
    [BsonElement("altText")]
    public string? AltText { get; set; }
    
    [BsonElement("displayOrder")]
    public int DisplayOrder { get; set; } = 0;
    
    [BsonElement("isMain")]
    public bool IsMain { get; set; } = false;
}
