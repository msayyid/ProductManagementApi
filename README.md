# Product Management API

A RESTful backend API for managing products, categories and suppliers,
built with C#, ASP.NET Core, Entity Framework Core and SQLite.

## Features

- Full CRUD operations for products
- Filtering products by availability
- Category creation and retrieval
- Supplier creation and retrieval
- One-to-many relationships between categories and products
- Many-to-many relationships between products and suppliers
- Supplier assignment and duplicate relationship prevention
- Foreign key validation
- Asynchronous database operations
- Named tuples for handling multiple service-level failure conditions
- Input validation and appropriate HTTP status codes
- Database migrations with existing data preservation
- Persistent storage using SQLite

## Technologies

| Technology | Purpose |
|---|---|
| C# | Programming language |
| .NET 10 | Application platform |
| ASP.NET Core | REST API framework |
| Entity Framework Core | Object-relational mapping |
| SQLite | Relational database |
| LINQ | Database querying and filtering |
| Dependency Injection | Dependency and lifetime management |
| Git | Version control |

## Application Architecture

The application separates HTTP request handling,
business logic and database access.

```text
HTTP Request
     |
     v
Controllers
     |
     v
Services
     |
     v
AppDbContext
     |
     v
Entity Framework Core
     |
     v
SQLite Database
```

### Project Structure

```text
ProductManagementApi/
├── Controllers/
│   ├── ProductsController.cs
│   ├── CategoriesController.cs
│   └── SuppliersController.cs
├── Services/
│   ├── ProductService.cs
│   ├── CategoryService.cs
│   └── SupplierService.cs
├── Models/
│   ├── Product.cs
│   ├── Category.cs
│   └── Supplier.cs
├── Data/
│   └── AppDbContext.cs
├── Migrations/
├── Properties/
├── Program.cs
├── appsettings.json
├── requests.http
└── ProductManagementApi.csproj
```

### Responsibilities

- Controllers handle HTTP requests, input validation
  and HTTP responses.
- Services contain application logic and database operations.
- Models represent database entities and their relationships.
- AppDbContext provides access to entities and manages change tracking.
- Migrations manage changes to the database schema.

## Database Design

### Entities

| Product | Category | Supplier |
|---|---|---|
| Id (PK) | Id (PK) | Id (PK) |
| Name | Name | Name |
| Price | | Email |
| IsAvailable | | |
| CategoryId (FK) | | |

### Relationships

**Category to Product (one-to-many)**

A category can contain multiple products.
Every product must belong to an existing category.

**Product to Supplier (many-to-many)**

A product can have multiple suppliers, and a supplier
can supply multiple products.

EF Core automatically manages the ProductSupplier junction table.

The junction table uses two foreign keys forming a composite
primary key, preventing duplicate product-supplier relationships.

```mermaid
erDiagram
    CATEGORY ||--o{ PRODUCT : contains
    PRODUCT ||--o{ PRODUCT_SUPPLIER : has
    SUPPLIER ||--o{ PRODUCT_SUPPLIER : supplies

    CATEGORY {
        int Id PK
        string Name
    }

    PRODUCT {
        int Id PK
        string Name
        decimal Price
        bool IsAvailable
        int CategoryId FK
    }

    SUPPLIER {
        int Id PK
        string Name
        string Email
    }

    PRODUCT_SUPPLIER {
        int ProductsId PK,FK
        int SuppliersId PK,FK
    }
```

### Cascade Deletion

The database uses cascade deletion for its required relationships.

- Deleting a category deletes its associated products.
- Deleting a product removes its supplier associations.
- Deleting a supplier removes its product associations,
  without deleting the products themselves.

## API Endpoints

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | /products | Retrieve all products |
| GET | /products/{id} | Retrieve a product by ID |
| GET | /products/available | Retrieve available products |
| POST | /products | Create a product |
| PUT | /products/{id} | Update a product |
| DELETE | /products/{id} | Delete a product |
| GET | /products/{id}/with-category | Retrieve product with its category |
| GET | /products/{id}/with-suppliers | Retrieve product with its suppliers |
| POST | /products/{productId}/suppliers/{supplierId} | Assign a supplier to a product |

### Categories

| Method | Endpoint | Description |
|---|---|---|
| POST | /categories | Create a category |
| GET | /categories/{id} | Retrieve a category by ID |
| GET | /categories/{id}/with-products | Retrieve category with its products |

### Suppliers

| Method | Endpoint | Description |
|---|---|---|
| POST | /suppliers | Create a supplier |
| GET | /suppliers/{id}/with-products | Retrieve supplier with its products |

## Database Migrations

The project demonstrates incremental database schema changes
using EF Core migrations.

| Migration | Purpose |
|---|---|
| InitialCreate | Create the initial Products table |
| AddCategories | Introduce categories and a nullable foreign key |
| MakeCategoryRequired | Make the category relationship required |
| AddSuppliers | Introduce suppliers and the junction table |

### Preserving Existing Data

The required category relationship was introduced in stages:

1. Add a nullable CategoryId foreign key.
2. Create a category.
3. Assign existing products to a valid category.
4. Make CategoryId non-nullable.
5. Apply the updated foreign key constraint.
6. Verify existing data and referential integrity.

This approach demonstrates how an existing database schema
can evolve without deleting its existing records.

The data backfill was performed manually during development.
For a populated database, this backfill must be performed before
applying the MakeCategoryRequired migration.

A fresh, empty database does not require this manual backfill.

## Error Handling

The application uses appropriate HTTP status codes
to communicate operation outcomes.

| Status Code | Meaning |
|---|---|
| 200 OK | Successful retrieval, update or supplier creation |
| 201 Created | Product or category successfully created |
| 204 No Content | Successful deletion or supplier assignment |
| 400 Bad Request | Invalid input or category |
| 404 Not Found | Requested resource does not exist |

### Named Tuples

The product update operation uses a named tuple to distinguish
between a missing product and an invalid category.

```csharp
Task<(Product? Product, bool InvalidCategory)>
```

| Return Value | Meaning |
|---|---|
| (null, false) | Product does not exist |
| (null, true) | Supplied category does not exist |
| (product, false) | Product successfully updated |

This allows the controller to return the appropriate HTTP response
without placing HTTP-specific logic inside the service layer.

### Validation

- Product names cannot be empty or whitespace.
- Product prices cannot be negative.
- Products must reference an existing category.
- Category names cannot be empty or whitespace.
- Supplier names and emails cannot be empty or whitespace.
- Duplicate supplier assignments are prevented.

## Getting Started

### Prerequisites

- .NET 10 SDK
- Entity Framework Core CLI tools

### Installation

Clone the repository:

```bash
git clone https://github.com/msayyid/ProductManagementApi.git
cd ProductManagementApi
```

Restore dependencies:

```bash
dotnet restore
```

Install the EF Core CLI tool if it is not already installed:

```bash
dotnet tool install --global dotnet-ef --version "10.*"
```

Create the SQLite database using the existing migrations:

```bash
dotnet ef database update
```

Run the application:

```bash
dotnet run
```

Use the URL displayed in the terminal to access the API.

The local SQLite database is excluded from version control
and can be recreated using the migrations.

## Example HTTP Requests

### 1. Create a Category

```http
POST /categories
Content-Type: application/json

{
  "name": "Electronics"
}
```

### 2. Create a Product

Use the category ID returned by the previous request.

```http
POST /products
Content-Type: application/json

{
  "name": "Laptop",
  "price": 899.99,
  "isAvailable": true,
  "categoryId": 1
}
```

### 3. Create a Supplier

```http
POST /suppliers
Content-Type: application/json

{
  "name": "Tech Distribution",
  "email": "sales@example.com"
}
```

### 4. Assign the Supplier to the Product

Use the actual product and supplier IDs returned by the API.

```http
POST /products/1/suppliers/1
```

### 5. Retrieve the Product with Its Suppliers

```http
GET /products/1/with-suppliers
```

### 6. Retrieve the Category with Its Products

```http
GET /categories/1/with-products
```

## Testing

The application has been manually tested using HTTP requests
and direct SQLite database inspection.

Tested scenarios include:

- Product CRUD operations
- Filtering available products
- Category creation and retrieval
- Retrieving related entities in both directions
- Creating products with valid and invalid categories
- Updating a product's category
- Updating nonexistent products
- Supplier creation and assignment
- Duplicate relationship prevention
- Handling nonexistent products and suppliers
- Invalid input handling
- Composite primary key verification
- Existing data preservation during migrations

All 16 dedicated many-to-many HTTP test cases passed
during development.

The repository includes a requests.http file containing
development and testing requests.

When testing a fresh database, create categories before products
and use the IDs returned by the API. Earlier development requests
may require updating to include CategoryId.

## Current Scope and Future Improvements

This project focuses on practical database-backed
backend development fundamentals.

The application currently returns entities directly from its
endpoints and uses ReferenceHandler.IgnoreCycles to handle
circular JSON references.

Potential improvements include:

- Request and response DTOs
- Improved API response design
- Centralized validation and exception handling
- Authentication and authorization
- Full category and supplier CRUD operations
- Removing supplier associations
- Automated migration data backfills
- Pagination, sorting and searching
- OpenAPI documentation
- Automated unit and integration tests
- PostgreSQL or SQL Server integration
- Docker containerization
- CI/CD pipelines
- Cloud deployment

## Learning Objectives

This project was developed as hands-on practice in:

- C# and ASP.NET Core backend development
- REST API design
- Layered application architecture
- Dependency injection and scoped services
- Asynchronous programming
- Relational database design
- Entity Framework Core
- Database migrations and schema evolution
- Change tracking
- Navigation properties and eager loading
- Foreign keys and composite primary keys
- One-to-many and many-to-many relationships
- Named tuples and tuple deconstruction
- Guard clauses and error handling
- Manual API testing and database verification
