using MongoDB.Bson.Serialization.Attributes;
using ShopBot.Core.Enums;

namespace ShopBot.Core.Entities;

public class Payment
{
    [BsonElement("amount")]
    public decimal Amount { get; set; }
    
    [BsonElement("status")]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    [BsonElement("method")]
    public PaymentMethod Method { get; set; }
    
    [BsonElement("transactionId")]
    public string? TransactionId { get; set; }
    
    [BsonElement("gatewayResponse")]
    public string? GatewayResponse { get; set; }
    
    [BsonElement("paidAt")]
    public DateTime? PaidAt { get; set; }
}
