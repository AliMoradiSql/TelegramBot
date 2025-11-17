namespace ShopBot.Contracts.Products;

public class CreateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<CreateProductImageDto>? Images { get; set; }
    public List<CreateProductSizeDto>? Sizes { get; set; }
}

public class CreateProductImageDto
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? AltText { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsMain { get; set; }
}

public class CreateProductSizeDto
{
    public string Size { get; set; } = string.Empty;
    public int Stock { get; set; }
}

public class UpdateProductDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public List<CreateProductImageDto>? Images { get; set; }
    public List<UpdateProductSizeDto>? Sizes { get; set; }
}

public class UpdateProductSizeDto
{
    public string Size { get; set; } = string.Empty;
    public int Stock { get; set; }
    public bool IsAvailable { get; set; }
}
