using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<StayDb>(options => options.UseSqlite("Data Source=stay.db"));
var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
// this is to occcupy the database with sample data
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
    if (!db.Bookings.Any())
    {
        db.Bookings.Add(new Booking
        {
            RoomId = 1,
            GuestName = "Test Guest",
            Email = "test@example.com",
            CheckIn = new DateOnly(2026, 12, 10),
            CheckOut = new DateOnly(2026, 12, 15),
            Guests = 1,
            Status = "Confirmed",
            TotalPrice = 5 * 70m
        });
        db.SaveChanges();
    }
    db.SaveChanges();
}

app.MapGet("/rooms", (StayDb db) => db.Rooms.ToList());
app.MapGet("/bookings", (StayDb db) => db.Bookings.ToList());

app.MapGet("/rooms/available", (DateOnly checkIn, DateOnly checkOut, int guests, StayDb db) =>
{
    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    // This is to check if the check in is set into past date.
    if (checkIn < today)
    {
        return Results.BadRequest("Check-in can't be in the past.");
    }
    // This will check if the checkout is the same day as the check in.
    if (checkOut <= checkIn)
    {
        return Results.BadRequest("Check-out must be after check-in.");
    }
    // This will check if theres a guest < 1.
    if (guests < 1)
    {
        return Results.BadRequest("At least 1 guest is required.");
    }

    List<Room> rooms = db.Rooms.Where(r => r.MaxGuests >= guests).ToList();

    List<Booking> bookings = db.Bookings.Where(b => b.Status != "Cancelled").ToList();

    List<Room> available = new List<Room>();
    foreach (Room room in rooms)
    {
        bool isFree = true;
        foreach (Booking booking in bookings)
        {
            // if booking.RoomId == room.Id AND Overlaps(...) -> isFree = false;
            if (booking.RoomId == room.Id && BookingRules.Overlaps(booking.CheckIn, booking.CheckOut, checkIn, checkOut))
            {
                isFree = false;
            }
        }
        if (isFree)
        {
            available.Add(room);
        }
    }
    return Results.Ok(available);
});

// for bookings with input validation
app.MapPost("/bookings", (Booking booking, StayDb db) =>
{
    // Stage 1: Clean input
    booking.GuestName = booking.GuestName?.Trim() ?? "";
    booking.Email = booking.Email?.Trim() ?? "";

    // Stage 2: Validate Booking model
    var validationResults = new List<ValidationResult>();
    var context = new ValidationContext(booking);

    bool isValid = Validator.TryValidateObject(
        booking,
        context,
        validationResults,
        validateAllProperties: true
    );

    if (!isValid)
    {
        return Results.BadRequest(
            validationResults.Select(v => v.ErrorMessage)
        );
    }

    // Stage 3: Check room
    Room? room = db.Rooms.FirstOrDefault(
        r => r.Id == booking.RoomId
    );

    if (room == null)
    {
        return Results.NotFound("Room not found.");
    }

    // Stage 4: Validate dates and guests
    DateOnly today = DateOnly.FromDateTime(DateTime.Today);

    if (booking.CheckIn < today)
    {
        return Results.BadRequest("Check-in can't be in the past.");
    }

    if (booking.CheckOut <= booking.CheckIn)
    {
        return Results.BadRequest("Check-out must be after check-in.");
    }

    if (booking.Guests < 1)
    {
        return Results.BadRequest("At least 1 guest is required.");
    }

    if (booking.Guests > room.MaxGuests)
    {
        return Results.BadRequest(
            $"This room allows at most {room.MaxGuests} guests."
        );
    }
    // Stage 5: Check booking conflicts
    bool hasConflict = db.Bookings.Any(b =>
        b.RoomId == booking.RoomId &&
        b.Status != "Cancelled" &&
        b.CheckIn < booking.CheckOut &&
        booking.CheckIn < b.CheckOut
    );

    if (hasConflict)
    {
        return Results.BadRequest(
            "Room is already booked for these dates."
        );
    }

    // Stage 6: Calculate and save booking
    booking.Id = 0;
    booking.Status = "Confirmed";

    int nights = booking.CheckOut.DayNumber -
                 booking.CheckIn.DayNumber;

    booking.TotalPrice = nights * room.PricePerNight;

    db.Bookings.Add(booking);
    db.SaveChanges();

    return Results.Ok(booking);
});

app.MapPut("/bookings/{id}/cancel", (int id, StayDb db) =>
{
    Booking? booking = db.Bookings.FirstOrDefault(b => b.Id == id);
    // for checking if the booking exist
    if (booking == null)
    {
        return Results.NotFound("Booking not found.");
    }
    //if the status is cancelled already it will stop it from cancelling again
    if (string.Equals(booking.Status, "Cancelled", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest("Booking is already cancelled.");
    }
    // changing the status to cancelled if users choose to cancel it
    booking.Status = "Cancelled";
    db.SaveChanges();
    return Results.Ok(booking);
});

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

    [Required(ErrorMessage = "Guest name should not be empty")]
    public string GuestName { get; set; } = "";

    [Required(ErrorMessage = "Guest Email should not be empty")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string Email { get; set; } = "";

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    [Range(1, int.MaxValue)]
    public int Guests { get; set; }
    public string Status { get; set; } = "Confirmed";
    public decimal TotalPrice { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

class StayDb : DbContext
{
    public StayDb(DbContextOptions<StayDb> options) : base(options) { }

    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Booking> Bookings => Set<Booking>();
}

static class BookingRules
{
    public static bool Overlaps(DateOnly aIn, DateOnly aOut, DateOnly bIn, DateOnly bOut)
    {
        bool aEndsBeforeBStarts = aOut <= bIn;
        bool bEndsBeforeAStarts = bOut <= aIn;
        bool theyAreApart = aEndsBeforeBStarts || bEndsBeforeAStarts;

        return !theyAreApart;
    }
}