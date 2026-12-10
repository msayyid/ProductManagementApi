using Microsoft.AspNetCore.Mvc;
using ProductManagementApi.Services;
using ProductManagementApi.Models;

namespace ProductManagementApi.Controllers;

[ApiController]
[Route("suppliers")]
public class SuppliersController : ControllerBase
{
    private readonly SupplierService _service;

    public SuppliersController(SupplierService service)
    {
        _service = service;
    }
    
    // create a supplier
    [HttpPost]
    public async Task<IActionResult> Create(Supplier supplier)
    {
        if (string.IsNullOrWhiteSpace(supplier.Name))
        {
            return BadRequest("Name cannot be empty");
        }

        if (string.IsNullOrWhiteSpace(supplier.Email))
        {
            return BadRequest("Email cannot be empty");
        }

        var createdSupplier = await _service.CreateAsync(supplier);
        return Ok(createdSupplier);
        
    }
    
    
    // retrieve a supplier with its porudct
    [HttpGet("{id}/with-products")]
    public async Task<IActionResult> GetByIdWithProducts(int id)
    {
        var supplier = await _service.GetByIdWithProductsAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }

        return Ok(supplier);
    }
    
    
}