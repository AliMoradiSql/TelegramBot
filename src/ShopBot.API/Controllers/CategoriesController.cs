// using Microsoft.AspNetCore.Mvc;
// using ShopBot.Core.Entities;
// using ShopBot.Core.Interfaces;
// using ShopBot.Contracts.Categories;

namespace ShopBot.API.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class CategoriesController : ControllerBase
// {
//     private readonly IUnitOfWork _unitOfWork;
//
//     public CategoriesController(IUnitOfWork unitOfWork)
//     {
//         _unitOfWork = unitOfWork;
//     }
//
//     [HttpGet]
//     public async Task<IActionResult> GetCategories()
//     {
//         var categories = await _unitOfWork.Categories.FindAsync(c => c.IsActive);
//         
//         var result = categories.Select(c => new CategoryDto
//         {
//             Id = c.Id,
//             Name = c.Name,
//             Description = c.Description,
//             IconUrl = c.IconUrl,
//             IsActive = c.IsActive
//         }).ToList();
//         
//         return Ok(result);
//     }
//
//     [HttpGet("{id}")]
//     public async Task<IActionResult> GetCategory(string id)
//     {
//         var category = await _unitOfWork.Categories.GetByIdAsync(id);
//         
//         if (category == null)
//             return NotFound();
//             
//         return Ok(new CategoryDto
//         {
//             Id = category.Id,
//             Name = category.Name,
//             Description = category.Description,
//             IconUrl = category.IconUrl,
//             IsActive = category.IsActive
//         });
//     }
//
//     [HttpPost]
//     public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto)
//     {
//         var category = new Category
//         {
//             Name = dto.Name,
//             Description = dto.Description,
//             IconUrl = dto.IconUrl,
//             IsActive = true
//         };
//
//         await _unitOfWork.Categories.AddAsync(category);
//         
//         return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, new CategoryDto
//         {
//             Id = category.Id,
//             Name = category.Name,
//             Description = category.Description,
//             IconUrl = category.IconUrl,
//             IsActive = category.IsActive
//         });
//     }
//
//     [HttpPut("{id}")]
//     public async Task<IActionResult> UpdateCategory(string id, [FromBody] UpdateCategoryDto dto)
//     {
//         var category = await _unitOfWork.Categories.GetByIdAsync(id);
//         
//         if (category == null)
//             return NotFound();
//
//         category.Name = dto.Name;
//         category.Description = dto.Description;
//         category.IconUrl = dto.IconUrl;
//         category.IsActive = dto.IsActive;
//
//         await _unitOfWork.Categories.UpdateAsync(category);
//         
//         return Ok(new CategoryDto
//         {
//             Id = category.Id,
//             Name = category.Name,
//             Description = category.Description,
//             IconUrl = category.IconUrl,
//             IsActive = category.IsActive
//         });
//     }
//
//     [HttpDelete("{id}")]
//     public async Task<IActionResult> DeleteCategory(string id)
//     {
//         // Check if category has products
//         var hasProducts = await _unitOfWork.Products.FirstOrDefaultAsync(p => p.CategoryId == id);
//         if (hasProducts != null)
//             return BadRequest("Cannot delete category with products. Please move or delete products first.");
//
//         var result = await _unitOfWork.Categories.DeleteAsync(id);
//         
//         if (!result)
//             return NotFound();
//             
//         return NoContent();
//     }
// }
