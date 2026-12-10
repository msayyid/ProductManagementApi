namespace ProductManagementApi.Models;

public class Product
{
    // primary key
    // ef recognizes id as the PK by convention
    // for our SQLite setup, the db generates its value 
    // when a new product is inserted
    public int Id { get; set; } 
    
    // non-nullable string, initialized to an empty string.
    // this does not prevent someone from entering an empty name
    public string Name { get; set; } = "";
    
    // its default value is zero
    public decimal Price { get; set; } 
    
    // default is false
    public bool IsAvailable { get; set; }  
    // bool and decimal are already non-nullable
    
    
    // foreign key to connect to the categories table
    public int CategoryId { get; set; } // this is an fk
    
    // this is a navigation property, nullable because the related
    // category might not have been loaded
    public Category? Category { get; set; }
    
    
    // a product can have many suppliers
    // collection navigation property
    public List<Supplier> Suppliers { get; set; } = new();

}


// private int Id { get; set; }
// private string Name { get; set; } = "";
//
//
// These should be public in our current EF Core setup.
//
//     By convention, EF Core discovers public properties with getters and setters. Additionally, our services and controllers need to access these properties.
//
//     Making something private doesn't make it a primary key or automatically generated.

