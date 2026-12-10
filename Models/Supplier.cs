namespace ProductManagementApi.Models;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    public string Email { get; set; } = ""; // non-nullable
    
    // a supplier can have many products
    public List<Product> Products { get; set; } = new(); // collection navigtion property
    
    // ef core recognises the many-to-many relationship
    // through collection navigation properties on both entities
    // ef core automatically creates a junction table containing two
    // foreign keys and a composite primary key
    // existing products don't require data population because they
    // can exist without any supplier relationships
}