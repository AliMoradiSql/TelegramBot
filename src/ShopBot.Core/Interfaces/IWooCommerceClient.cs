using System.Text.Json.Serialization;

namespace ShopBot.Core.Interfaces;

public interface IWooCommerceClient
{
    Task<(IReadOnlyList<WooCategory> categories, int totalPages)> GetCategoriesAsync(int page = 1, int perPage = 50, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<WooProduct> products, int totalPages)> GetProductsAsync(int? categoryId = null, int page = 1, int perPage = 20, CancellationToken cancellationToken = default);
    Task<WooProduct?> GetProductAsync(long id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<WooVariation>> GetProductVariationsAsync(long productId, CancellationToken cancellationToken = default);
}

public record WooCategory
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public WooCategoryImage? Image { get; init; }
}

public record WooCategoryImage
{
    public string Src { get; init; } = string.Empty;
}

public record WooProduct
{
    public long Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Permalink { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty; // simple | variable
    public string Status { get; init; } = string.Empty; // publish
    public string Price { get; init; } = string.Empty; // string per Woo
    public string Regular_Price { get; init; } = string.Empty;
    public string Sale_Price { get; init; } = string.Empty;
    public bool On_Sale { get; init; }
    public string Stock_Status { get; init; } = string.Empty; // instock | outofstock
    public int? Stock_Quantity { get; init; }
    public bool Manage_Stock { get; init; }
    public IReadOnlyList<WooImage> Images { get; init; } = Array.Empty<WooImage>();
}

public record WooImage
{
    public string Src { get; init; } = string.Empty;
}

public record WooVariation
{
    public long Id { get; init; }
    public string Price { get; init; } = string.Empty;
    public string Regular_Price { get; init; } = string.Empty;
    public string Sale_Price { get; init; } = string.Empty;
    public string Stock_Status { get; init; } = string.Empty;
    public int? Stock_Quantity { get; init; }
    public IReadOnlyList<WooVariationAttribute> Attributes { get; init; } = Array.Empty<WooVariationAttribute>();
}

public record WooVariationAttribute
{
    public string Name { get; init; } = string.Empty;
    public string Option { get; init; } = string.Empty;
}


