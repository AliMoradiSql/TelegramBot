// using MediatR;
// using Microsoft.AspNetCore.Mvc;
// using ShopBot.Features.Products;
// using ShopBot.Core.Entities;
// using ShopBot.Core.Interfaces;
// using ShopBot.Contracts.Products;

namespace ShopBot.API.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class ProductsController : ControllerBase
// {
//     private readonly IMediator _mediator;
//     private readonly IUnitOfWork _unitOfWork;
//
//     public ProductsController(IMediator mediator, IUnitOfWork unitOfWork)
//     {
//         _mediator = mediator;
//         _unitOfWork = unitOfWork;
//     }
//
//     [HttpGet]
//     public async Task<IActionResult> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] string? categoryId = null)
//     {
//         var result = await _mediator.Send(new GetProducts.Query(page, pageSize, categoryId));
//         
//         if (result.IsFailure)
//             return BadRequest(result.Error);
//             
//         return Ok(result.Value);
//     }
//
//     [HttpGet("{id}")]
//     public async Task<IActionResult> GetProduct(string id)
//     {
//         var product = await _unitOfWork.Products.GetByIdAsync(id);
//         
//         if (product == null)
//             return NotFound();
//             
//         return Ok(product);
//     }
//
//     [HttpPost]
//     public async Task<IActionResult> CreateProduct([FromBody] CreateProductDto dto)
//     {
//         var product = new Product
//         {
//             Name = dto.Name,
//             Description = dto.Description,
//             Price = dto.Price,
//             Stock = dto.Stock,
//             CategoryId = dto.CategoryId,
//             ImageUrl = dto.ImageUrl,
//             IsActive = true,
//             Images = dto.Images?.Select(img => new ProductImage
//             {
//                 ImageUrl = img.ImageUrl,
//                 AltText = img.AltText,
//                 DisplayOrder = img.DisplayOrder,
//                 IsMain = img.IsMain
//             }).ToList() ?? new List<ProductImage>(),
//             Sizes = dto.Sizes?.Select(size => new ProductSize
//             {
//                 Size = size.Size,
//                 Stock = size.Stock,
//                 IsAvailable = true
//             }).ToList() ?? new List<ProductSize>()
//         };
//
//         await _unitOfWork.Products.AddAsync(product);
//         
//         return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
//     }
//
//     [HttpPut("{id}")]
//     public async Task<IActionResult> UpdateProduct(string id, [FromBody] UpdateProductDto dto)
//     {
//         var product = await _unitOfWork.Products.GetByIdAsync(id);
//         
//         if (product == null)
//             return NotFound();
//
//         product.Name = dto.Name;
//         product.Description = dto.Description;
//         product.Price = dto.Price;
//         product.Stock = dto.Stock;
//         product.CategoryId = dto.CategoryId;
//         product.ImageUrl = dto.ImageUrl;
//         product.IsActive = dto.IsActive;
//
//         if (dto.Images != null)
//         {
//             product.Images = dto.Images.Select(img => new ProductImage
//             {
//                 ImageUrl = img.ImageUrl,
//                 AltText = img.AltText,
//                 DisplayOrder = img.DisplayOrder,
//                 IsMain = img.IsMain
//             }).ToList();
//         }
//
//         if (dto.Sizes != null)
//         {
//             product.Sizes = dto.Sizes.Select(size => new ProductSize
//             {
//                 Size = size.Size,
//                 Stock = size.Stock,
//                 IsAvailable = size.IsAvailable
//             }).ToList();
//         }
//
//         await _unitOfWork.Products.UpdateAsync(product);
//         
//         return Ok(product);
//     }
//
//     [HttpDelete("{id}")]
//     public async Task<IActionResult> DeleteProduct(string id)
//     {
//         var result = await _unitOfWork.Products.DeleteAsync(id);
//         
//         if (!result)
//             return NotFound();
//             
//         return NoContent();
//     }
// }
