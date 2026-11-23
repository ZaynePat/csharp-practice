using System.Globalization;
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

app.MapPost("/products", (Product newProduct) =>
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
    if (newProduct.Name.Contains(','))
    {
        return Results.BadRequest("Names can't contain commas.");
    }
    foreach (Product product in products)
    {
        if (product.Name.ToLower() == newProduct.Name.Trim().ToLower())
        {
            return Results.BadRequest("Product already exists.");
        }
    }
    newProduct.Name = newProduct.Name.Trim();
    products.Add(newProduct);
    ProductStorage.Save(products);
    return Results.Ok(newProduct);
});

app.MapDelete("/products/{name}", (string name) =>
{

    Product? found = null;
    foreach (Product product in products)
    {
        if (product.Name.Trim().ToLower() == name.Trim().ToLower())
        {
            found = product;
        }
    }
    if (found == null)
    {
        return Results.NotFound("Product not found.");
    }
    products.Remove(found);
    ProductStorage.Save(products);
    return Results.Ok("Removed.");
});
app.MapPut("/products/{name}", (string name, Product updated) =>
{
    Product? found = null;
    foreach (Product product in products)
    {
        if (product.Name.Trim().ToLower() == name.Trim().ToLower())
        {
            found = product;
        }
    }
    if (found == null)
    {
        return Results.NotFound("Product not found.");
    }
    if (updated.Quantity < 0)
    {
        return Results.BadRequest("Quantity cant be negative. ");
    }
    found.Quantity = updated.Quantity;
    ProductStorage.Save(products);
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

static class ProductStorage
{
    const string FileName = "products.csv";

    public static void Save(List<Product> products)
    {
        List<string> lines = new List<string>();
        foreach (Product product in products)
        {
            string price = product.Price.ToString(CultureInfo.InvariantCulture);
            string line = $"{product.Name},{product.Quantity},{price}";
            lines.Add(line);
        }
        File.WriteAllLines(FileName, lines);
    }

    public static List<Product> Load()
    {
        List<Product> products = new List<Product>();

        if (!File.Exists(FileName))
        {
            return products;
        }

        string[] lines = File.ReadAllLines(FileName);

        foreach (string line in lines)
        {
            Product? product = ParseProduct(line);
            if (product != null)
            {
                products.Add(product);
            }
        }
        return products;
    }

    static Product? ParseProduct(string line)
    {
        string[] parts = line.Split(',');
        if (parts.Length != 3)
        {
            return null;
        }
        if (string.IsNullOrWhiteSpace(parts[0]))
        {
            return null;
        }
        if (!int.TryParse(parts[1], out int quantity) || quantity < 0)
        {
            return null;
        }
        if (!decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
        {
            return null;
        }
        Product product = new Product();
        product.Name = parts[0].Trim();
        product.Quantity = quantity;
        product.Price = price;
        return product;

    }

}
    class InventoryDb : DbContext
    {
        public InventoryDb(DbContextOptions<InventoryDb> options) : base(options) { }

        public DbSet<Product> Products => Set<Product>();
    }