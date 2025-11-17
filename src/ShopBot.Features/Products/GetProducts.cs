using MediatR;
using ShopBot.Core.Common;
using ShopBot.Core.Interfaces;
using ShopBot.Contracts.Products;

namespace ShopBot.Features.Products;

public static class GetProducts
{
    // Query
    public record Query(int Page = 1, int PageSize = 10, string? CategoryId = null) : IRequest<Result<ProductListDto>>;

    // Handler
    public class Handler : IRequestHandler<Query, Result<ProductListDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public Handler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<ProductListDto>> Handle(Query request, CancellationToken cancellationToken)
        {
            var products = await _unitOfWork.Products.FindAsync(p => 
                p.IsActive && 
                (string.IsNullOrEmpty(request.CategoryId) || p.CategoryId == request.CategoryId));

            var productsList = products
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Stock = p.Stock,
                    ImageUrl = p.ImageUrl,
                    CategoryId = p.CategoryId,
                    Images = p.Images.Select(img => new ProductImageDto
                    {
                        ImageUrl = img.ImageUrl,
                        AltText = img.AltText,
                        IsMain = img.IsMain
                    }).ToList(),
                    Sizes = p.Sizes.Where(s => s.IsAvailable).Select(s => new ProductSizeDto
                    {
                        Size = s.Size,
                        Stock = s.Stock,
                        IsAvailable = s.IsAvailable
                    }).ToList()
                })
                .ToList();

            var totalCount = await _unitOfWork.Products.CountAsync(p => 
                p.IsActive && 
                (string.IsNullOrEmpty(request.CategoryId) || p.CategoryId == request.CategoryId));

            return Result.Success(new ProductListDto
            {
                Products = productsList,
                TotalCount = (int)totalCount,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize)
            });
        }
    }
}
