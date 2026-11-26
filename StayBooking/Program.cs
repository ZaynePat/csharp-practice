using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<StayDb>(options => options.UseSqlite("Data Source=stay.db"));
var app = builder.Build();
app.UseStaticFiles();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StayDb>();
    db.Database.EnsureCreated();
    if (!db.Rooms.Any())
        db.Rooms.AddRange(
            new Room
            {
                Name = "Classic Twin Room",
                Type = "Standard",
                PricePerNight = 70,
                MaxGuests = 2,
                Description = "Two comfortable beds, a cozy sofa, and warm wood floors. A relaxed choice for friends or colleagues.",
                ImageUrl = "/images/room2.jpg"
            },
            new Room
            {
                Name = "Twin Room with Desk",
                Type = "Standard",
                PricePerNight = 75,
                MaxGuests = 2,
                Description = "Bright and simple, with two beds, a work desk, and plenty of natural light.",
                ImageUrl = "/images/room4.jpg"
            },
            new Room
            {
                Name = "Executive King Room",
                Type = "Deluxe",
                PricePerNight = 95,
                MaxGuests = 2,
                Description = "A large king bed under warm ambient lighting, with a lounge sofa and a full work desk.",
                ImageUrl = "/images/room1.jpg"
            },
            new Room
            {
                Name = "City Night View Room",
                Type = "Deluxe",
                PricePerNight = 105,
                MaxGuests = 2,
                Description = "Watch the skyline light up from your window, with armchairs and a desk for a comfortable stay.",
                ImageUrl = "/images/room3.jpg"
            },
            new Room
            {
                Name = "Premier City View Room",
                Type = "Deluxe",
                PricePerNight = 115,
                MaxGuests = 2,
                Description = "A plush leather headboard, rich warm tones, and a wide window over the city.",
                ImageUrl = "/images/room5.jpg"
            },
            new Room
            {
                Name = "Balcony Suite",
                Type = "Suite",
                PricePerNight = 160,
                MaxGuests = 3,
                Description = "Step onto your own balcony for fresh air and a skyline view, then relax in a spacious suite.",
                ImageUrl = "/images/room6.jpg"
            },
            new Room
            {
                Name = "Skyline Suite",
                Type = "Suite",
                PricePerNight = 190,
                MaxGuests = 4,
                Description = "Floor-to-ceiling windows frame the city, with a separate sitting area for guests to relax together.",
                ImageUrl = "/images/room7.jpg"
            }
        );
    db.SaveChanges();
}

app.MapGet("/rooms", (StayDb db) => db.Rooms.ToList());

app.Run();

class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";        // e.g. Standard, Deluxe, Suite
    public decimal PricePerNight { get; set; }
    public int MaxGuests { get; set; }
    public string Description { get; set; } = "";
    public string ImageUrl { get; set; } = "";
}

class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string GuestName { get; set; } = "";
    public string Email { get; set; } = "";
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int Guests { get; set; }
}

class StayDb : DbContext
{
    public StayDb(DbContextOptions<StayDb> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
}