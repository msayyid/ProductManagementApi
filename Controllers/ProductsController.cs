using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using ProductManagementApi.Services;
using ProductManagementApi.Models;
using SQLitePCL;

namespace ProductManagementApi.Controllers;

[ApiController]
[Route("products")]
public class ProductsController : ControllerBase
{
    private readonly ProductService _service;

    public ProductsController(ProductService service)
    {
        _service = service;
    }
    
    // create a product -> modified
    [HttpPost]
    public async Task<IActionResult> Create(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (product.Price < 0)
        {
            return BadRequest("Price cannot be negative");
        }

        var createdProduct = await _service.CreateAsync(product);
        if (createdProduct is null)
        {
            return BadRequest("The supplied category doesn't exist");
        }
        
        return CreatedAtAction(
            nameof(GetById), // function that can retrieve it
                new { id = createdProduct.Id }, // what to pass to the function above
                createdProduct); // the product itself
    }
    
    // Get by id
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _service.GetByIdAsync(id);
        if (product is null)
        {
            return NotFound();
        }
        return Ok(product);
    }
    
    // retrieve all products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _service.GetAllAsync();
        return Ok(products);
    }
    
    // retrieve available products
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailable()
    {
        var availableProducts = await _service.GetAvailableAsync();
        return Ok(availableProducts);
    }
    
    
    // update a product
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Product updatedProduct)
    {
        if (string.IsNullOrWhiteSpace(updatedProduct.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (updatedProduct.Price < 0)
        {
            return BadRequest("Price cannot be negative");
        }
        
        // deconstruct the tuple returned by the service
        // into two separate variables
        var (product, invalidCategory) = await _service.UpdateAsync(id, updatedProduct);
        
        // check the category error first because an invalid 
        // category also results in a null product being returned
        if (invalidCategory)
        {
            return BadRequest("the supplied category doens' texist");
        }
        
        // if there is no category error but the product is null,
        // the requested product was not found
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
    
    
    // delete a product 
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        bool result = await _service.DeleteAsync(id);
        if (result)
        {
            return NoContent();
        }

        return NotFound();
    }
    
    
    // retrieve a product with its category
    [HttpGet("{id}/with-category")]
    public async Task<IActionResult> GetByIdWithCategory(int id)
    {
        var product = await _service.GetByIdWithCategoryAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
    
    
    
    
    // ------
    // retrieve a product with its suppliers
    [HttpGet("{id}/with-suppliers")]
    public async Task<IActionResult> GetByIdWithSuppliers(int id)
    {
        var product = await _service.GetByIdWithSuppliersAsync(id);
        if (product is null)
        {
            return NotFound();
        }

        return Ok(product);
    }
    
    // assign a supplier to a product
    [HttpPost("{productId}/suppliers/{supplierId}")]
    public async Task<IActionResult> AddSupplierToProduct(int productId, int supplierId)
    {
        var result = await _service.AddSupplierToProductAsync(productId, supplierId);
        if (!result)
        {
            return NotFound();
        }

        return NoContent();
    }
}