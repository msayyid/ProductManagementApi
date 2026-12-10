using Microsoft.AspNetCore.Mvc;
using ProductManagementApi.Services;
using ProductManagementApi.Models;

namespace ProductManagementApi.Controllers;
[ApiController]
[Route("categories")]
public class CategoriesController : ControllerBase
{
    private readonly CategoryService _service;

    public CategoriesController(CategoryService service)
    {
        _service = service;
    }
    
    // create a cateogyr
    [HttpPost]
    public async Task<IActionResult> Create(Category category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return BadRequest("name cannot be empty");
        }

        var createdCategory = await _service.CreateAsync(category);
        return CreatedAtAction(
            nameof(GetById),
            new { id = createdCategory.Id },
            createdCategory);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var category = await _service.GetByIdAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return Ok(category);
    }


    [HttpGet("{id}/with-products")]
    public async Task<IActionResult> GetByIdWithProducts(int id)
    {
        var category = await _service.GetByIdWithProductsAsync(id);
        if (category is null)
        {
            return NotFound();
        }

        return Ok(category);
    }
    
    
}