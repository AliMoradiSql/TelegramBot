using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Attributes;

namespace ShopBot.Core.Entities;

[BsonCollection("users")]
public class User : BaseEntity
{
    [BsonElement("telegramId")]
    public long TelegramId { get; set; }
    
    [BsonElement("firstName")]
    public string FirstName { get; set; } = string.Empty;
    
    [BsonElement("lastName")]
    public string? LastName { get; set; }
    
    [BsonElement("username")]
    public string? Username { get; set; }
    
    [BsonElement("phoneNumber")]
    public string? PhoneNumber { get; set; }
    
    [BsonElement("isAdmin")]
    public bool IsAdmin { get; set; } = false;
    
    [BsonElement("isBlocked")]
    public bool IsBlocked { get; set; } = false;
    
    [BsonElement("lastActivity")]
    public DateTime LastActivity { get; set; } = DateTime.UtcNow;
}
