namespace ProductManagementApi.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = ""; // non-nullable
    
    // so one category can have many products
    public List<Product> Products { get; set; } = new(); // collection navigation property
}