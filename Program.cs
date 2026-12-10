using Microsoft.EntityFrameworkCore;
using ProductManagementApi.Data;
using ProductManagementApi.Models;
using ProductManagementApi.Services;

// handling circular references
using System.Text.Json.Serialization;


var builder = WebApplication.CreateBuilder(args);

// register AppDbContext with DI
builder.Services.AddDbContext<AppDbContext>(options => 
{
    options.UseSqlite( // configure EF Core to use SQLite
        // retrieve the connection string from appsettings.json
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
});


// register product service with DI container,
// allowing ASP.NET Core to inject it into controllers
// scoped means one instance per HTTP request (when needed).
builder.Services.AddScoped<ProductService>();


// register the services required for controller-based APIs
// builder.Services.AddControllers();


// handling circular references
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // prevent JSON serialization errors caused by circular references
    options.JsonSerializerOptions.ReferenceHandler =
        ReferenceHandler.IgnoreCycles;
    // this prevents the serialization error by replacing circular
    // references with null.
});


// register the Category Service with DI
builder.Services.AddScoped<CategoryService>(); // this makes it available for the controllers' use


// register the Supplier service with DI
builder.Services.AddScoped<SupplierService>(); 


var app = builder.Build();

app.MapGet("/", () => "Hello World!");

// map controller routes so incoming HTTP requests
// can reach the appropriate controller endpoints
app.MapControllers();

app.Run();


// Milestone 10 - Mixed Practice

// section 1 - Fundamentals and setup

// Task 1 — Explain the concepts
// In your own words, explain:
// - What is EF Core?
// EF Core stands for Entity Framework Core. It is an ORM (Object-Relational Mapper) that allows us to interact with relational databases using C# objects and LINQ instead of manually writing SQL for every operation.
// C# objects / LINQ
//     ↓
// EF Core
//     ↓
// SQL
//     ↓
// Database
    
// EF Core is an ORM that allows us to interact
// with a database using C# objects and LINQ.
// ======================================================

// - What is an entity?
// An entity is a C# object representing data in the database.
// An entity class typically maps to a table,
// and an entity instance represents one row.
// ======================================================

// - What is DbContext?
// DbContext is EF Core's main database workspace.
// It allows us to query data, track changes
// and save those changes to the database.
// ======================================================


// - What is DbSet<T>?
// DbSet<T> is EF Core's access point for querying,
// adding and removing entities of a particular type.
// It typically corresponds to a database table.
// ======================================================


// - What is SaveChangesAsync() responsible for?
// SaveChangesAsync() asynchronously saves tracked
// additions, modifications and deletions to the database.
// ======================================================

// task 2 - create an entity
// - if i remember correctly, entities are created inside models directory

// task 3 - create a DbContext
// i honestly couldnt remember how to do this myself, i am looking at the previous codes

// ok, so AppDbContext goes into the data directory
// i coulnd't remember how it was done, i looked at the code and still, i have some doubts


// task 4 - database configuration 
// appsettings.json is fixed, i did look at the code

// and i m not very sure about my program cs

// and yep, not good in here


// task 5 - migrations

// a) Which two EF Core NuGet packages do we need for our SQLite migration-based setup?
// You couldn't remember them.
//     dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"
//
//
// Provides the SQLite database provider.
//     dotnet add package Microsoft.EntityFrameworkCore.Design --version "10.*"
//
//
// Provides design-time functionality needed by the migration tools.
//
//     We also previously installed the EF Core CLI tool globally:
// dotnet tool install --global dotnet-ef --version "10.*"
//
//
// You don't need to install the global tool again for every project.
//
//     You can check whether it is installed using:
// dotnet ef --version
// ==================================================

// b) Which command creates the initial migration?
// dotnet ef migrations add InitialCreate

// c) Which command applies the migration to the database?
// dotnet ef database update // i think this was the one

// d) Suppose we later add a Description property to Product. What should we do to update the existing database schema?
// Your answer:
// We have to create a new migration. Whenever the database is changed structurally, we have to make a new migration.
//
//     Correct
// For example, after adding:
// public string Description { get; set; } = "";
//
//
// We would run:
// dotnet ef migrations add AddProductDescription
//     dotnet ef database update
//
//
//     No need to delete the database or previous migrations.

// e) What is the difference between creating a migration and applying a migration?
// Your answer was partially correct.
//     dotnet ef migrations add InitialCreate
//
//
//     Generates instructions describing the database schema changes. It does not apply those changes to the database yet.
//     dotnet ef database update
//
//
// Executes pending migrations against the database.





// -- migrations 
// protected override void Up(MigrationBuilder migrationBuilder)
// {
//     // Remove the existing foreign key constraint
//     // before modifying the CategoryId column.
//     migrationBuilder.DropForeignKey(
//         name: "FK_Products_Categories_CategoryId",
//         table: "Products");
// 
//     // Change CategoryId from nullable to non-nullable.
//     // Every product must now belong to a category.
//     migrationBuilder.AlterColumn<int>(
//         name: "CategoryId",
//         table: "Products",
//         type: "INTEGER",
//         nullable: false, // NULL values are no longer allowed.
//         defaultValue: 0, // Default value introduced by EF Core.
//         oldClrType: typeof(int),
//         oldType: "INTEGER",
//         oldNullable: true); // The column was previously nullable.
// 
//     // Recreate the foreign key constraint.
//     // CategoryId must reference an existing category's Id.
//     migrationBuilder.AddForeignKey(
//         name: "FK_Products_Categories_CategoryId",
//         table: "Products",
//         column: "CategoryId",
//         principalTable: "Categories",
//         principalColumn: "Id",
// 
//         // If a category is deleted, all products
//         // belonging to that category are also deleted.
//         onDelete: ReferentialAction.Cascade);
// }




//// Cascade deletion automatically deletes dependent entities
// // when their parent entity is deleted.
// 
// // EF Core warns about potential data loss when changing
// // an existing nullable column to a non-nullable column.
// // We populated all existing foreign keys before migrating.