namespace ShopBot.Core.Settings;

public class WooCommerceSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ConsumerKey { get; set; } = string.Empty;
    public string ConsumerSecret { get; set; } = string.Empty;
    public int DefaultPerPage { get; set; } = 20;
    public int CacheSeconds { get; set; } = 120;
}


