//using System.Globalization;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<InventoryDb>(options => options.UseSqlite("Data Source=inventory.db"));
var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InventoryDb>();
    db.Database.EnsureCreated();
}
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/products", (InventoryDb db) => db.Products.ToList());
app.MapGet("/products/low", (InventoryDb db) =>
    db.Products.Where(p => p.Quantity <= 5).ToList());

app.MapPost("/products", (Product newProduct, InventoryDb db) =>
{

    if (string.IsNullOrWhiteSpace(newProduct.Name))
    {
        return Results.BadRequest("Name is required.");
    }
    if (newProduct.Quantity < 0)
    {
        return Results.BadRequest("Quantity can't be negative.");
    }
    if (newProduct.Price < 0)
    {
        return Results.BadRequest("Price can't be negative.");
    }
    if (db.Products.Any(p => p.Name.ToLower() == newProduct.Name.Trim().ToLower()))
    {
        return Results.BadRequest("Product already exists.");
    }
    newProduct.Id = 0;
    newProduct.Name = newProduct.Name.Trim();
    db.Products.Add(newProduct);
    db.SaveChanges();
    return Results.Ok(newProduct);
});
// for deleting
app.MapDelete("/products/{name}", (string name, InventoryDb db) =>
{

    Product? found = db.Products.FirstOrDefault(p => p.Name.ToLower() == name.Trim().ToLower());
    if (found == null)
    {
        return Results.NotFound("Product not found.");
    }
    db.Products.Remove(found);
    db.SaveChanges();
    return Results.Ok("Removed.");
});
// updating
app.MapPut("/products/{name}", (string name, Product updated, InventoryDb db) =>
{
    Product? found = db.Products.FirstOrDefault(p => p.Name.ToLower() == name.Trim().ToLower());
    if (found == null)
    {
        return Results.NotFound("Product not found.");
    }
    if (updated.Quantity < 0)
    {
        return Results.BadRequest("Quantity cant be negative. ");
    }
    found.Quantity = updated.Quantity;
    db.SaveChanges();
    return Results.Ok(found);
});

app.Run();

class Product
{
    public int Id { get; set; } // new addition
    public string Name { get; set; } = "";
    public int Quantity { get; set; }
    public decimal Price { get; set; }
}

class InventoryDb : DbContext
{
    public InventoryDb(DbContextOptions<InventoryDb> options) : base(options) { }

    public DbSet<Product> Products => Set<Product>();
}