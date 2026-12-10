namespace ProductManagementApi.Data;
using ProductManagementApi.Models;
using Microsoft.EntityFrameworkCore;


// inherit EF Core's DbContext functionality
public class AppDbContext : DbContext
{
    // receive database configuration through DI
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) // pass configuration to the parent DbContext
    {

    }
    
    // DbSet tells EF which entity type we want to work with through our context
    // EF Core access point for Products data
    // null! suppresses the compiler's nullability warning
    // because EF Core will initialize this property
    public DbSet<Product> Products { get; set; } = null!;

    public DbSet<Category> Categories { get; set; } = null!;
    // access point to the categories table for us
    
    
    // now the access point to the suppliers table
    public DbSet<Supplier> Suppliers { get; set; } = null!;
}