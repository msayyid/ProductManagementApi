using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;

namespace ProductManagementApi.Services;
using ProductManagementApi.Models;

public class ProductService
{
    // first we bring access to the database
    private readonly AppDbContext _context;

    public ProductService(AppDbContext context)
    {
        _context = context; // receive context from DI
    }
    
    // create a product
    // public async Task<Product> CreateAsync(Product product)
    // {
    //     // tell ef core to tack this product as a new entity
    //     // nothing has been inserted into the database yet
    //     _context.Products.Add(product);
    //     
    //     // persist the tracked changes to the database
    //     // ef core executes an insert and populates the generated Id
    //     await _context.SaveChangesAsync();
    //     return product;
    // }
    
    // create a product making sure the category exists
    public async Task<Product?> CreateAsync(Product product)
    {
        // check whether the provided category exists in the database
        bool categoryExists = await _context.Categories
            .AnyAsync(c => c.Id == product.CategoryId);
        
        // prevent creating a product with an invalid foriegn key
        if (!categoryExists)
        {
            return null;
        }

        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }
    
    // retrieve all products
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products.ToListAsync();
    }
    
    
    // retrieve a product by id
    public async Task<Product?> GetByIdAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        return product;
    }
    
    // retrieve available products
    public async Task<List<Product>> GetAvailableAsync()
    {
        // filtering condition to the database query
        // filtering at the db level reduces unnecessary 
        // data retrieval and application memory usage
        return await _context.Products.Where(p => p.IsAvailable).ToListAsync();
    }
    
    
    // // updata a product
    // public async Task<Product?> UpdateAsync(int id, Product updatedProduct)
    // {
    //     var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
    //
    //     if (product is null)
    //     {
    //         return null;
    //     }
    //
    //     product.Name = updatedProduct.Name;
    //     product.IsAvailable = updatedProduct.IsAvailable;
    //     product.Price = updatedProduct.Price;
    //     await _context.SaveChangesAsync();
    //     return product;
    //     // EF Core automatically tracks entities retrieved from the database.
    //     // When we modify their properties, EF Core detects the changes.
    //     // SaveChangesAsync() persists those changes, so Update() is not needed.
    // }
    
    
    // ---- update product with a possible category failure
    public async Task<(Product? Product, bool InvalidCategory)> UpdateAsync(int id, Product updatedProduct)
    {
        // get the product
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        
        // if the product doesn't exist, there's nothing to update
        // no need to check the category
        if (product is null)
        {
            return (null, false);
        }
        
        // check whether the category exists
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == updatedProduct.CategoryId);
        
        // product exists, but the supplied category is invalid
        if (!categoryExists)
        {
            return (null, true);
        }
        
        // both checks passed. modify the tracked entity

        product.Name = updatedProduct.Name;
        product.CategoryId = updatedProduct.CategoryId;
        product.IsAvailable = updatedProduct.IsAvailable;
        product.Price = updatedProduct.Price;
        await _context.SaveChangesAsync();

        return (product, false);
    }
    
    // delete a product
    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return false;
        }

        
        // EF Core cannot automatically detect that we want to delete an entity
        // Remove() marks the entity as Deleted in the change tracker
        // SaveChangesAsync() executes the actual DELETE operation
        _context.Products.Remove(product);
        await _context.SaveChangesAsync();
        return true;

    }
    
    
    
    // -----
    // retrieve a product with its category
    public async Task<Product?> GetByIdWithCategoryAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        return product;
    }
    
    
    
    
    // retrieve a product with its suppliers
    public async Task<Product?> GetByIdWithSuppliersAsync(int id)
    {
        var product = await _context.Products
            .Include(p => p.Suppliers)
            .FirstOrDefaultAsync(p => p.Id == id);

        return product;
    }
    
    // assign a supplier to a product
    public async Task<bool> AddSupplierToProductAsync(int productId, int supplierId)
    {
        
        // retrieve the product and its existing supplier relationships
        var product = await _context.Products
            .Include(p => p.Suppliers)
            .FirstOrDefaultAsync(p => p.Id == productId);
        
        if (product is null)
        {
            return false;
        }

        var supplier = await _context.Suppliers
            // .Include(s => s.Products) // this is not needed
            .FirstOrDefaultAsync(s => s.Id == supplierId);
        if (supplier is null)
        {
            return false;
        }
        
        // check whether the relationship already exists
        // if (product.Suppliers.Contains(supplier))
        // {
        //     return true; // i m very much not sure in here
        // }
        if (product.Suppliers.Any(s => s.Id == supplierId))
        {
            return true;
        }

        product.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return true; // i m avery much not sure, i will need commenting pelase
    }
    
}