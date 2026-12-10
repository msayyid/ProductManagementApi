using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;
using ProductManagementApi.Models;
using SQLitePCL;

namespace ProductManagementApi.Services;

public class CategoryService
{
    private readonly AppDbContext _context;

    public CategoryService(AppDbContext context)
    {
        _context = context; // receive the configuration from DI
    } // also need to register CategoryService in the Program.cs
    
    // create a category
    public async Task<Category> CreateAsync(Category category)
    {
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return category;
    }
    
    
    // retrieve a category with its products
    public async Task<Category?> GetByIdWithProductsAsync(int id)
    {
        var category = await _context.Categories
            .Include(c => c.Products)
            .FirstOrDefaultAsync(c => c.Id == id);
        
        return category;
    }
    
    
    // retrieve a category by id
    public async Task<Category?> GetByIdAsync(int id)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
        return category;
    }
    
    
}