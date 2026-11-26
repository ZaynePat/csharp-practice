var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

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