# StayBooking

A hotel room booking site built with ASP.NET Core. Visitors search for rooms by dates and number of guests, and the API only returns rooms that are free for every night of the stay.

The project is a work in progress. The room search is finished, and the booking route and the web pages are the next steps.

## Features

- Room catalog with photos, types, prices, and guest limits
- Availability search by check-in date, check-out date, and number of guests
- Double-booking protection: a stay can't overlap an existing booking for the same room
- Same-day turnover: a guest can check in on the day another guest checks out
- Cancelled bookings don't block a room
- Data stored in SQLite using Entity Framework Core, with sample rooms added on first run

## Tech stack

- C# and ASP.NET Core (minimal API)
- Entity Framework Core with SQLite
- HTML, CSS, and JavaScript for the front end (planned)

## How to run

```
cd StayBooking
dotnet run
```

Open the address shown in the terminal, for example `http://localhost:5004`. The port can differ on your machine.

The database file `stay.db` is created automatically on the first run, and the sample rooms are added when the table is empty. To reset the data, stop the app and delete `stay.db` (and any `stay.db-shm` and `stay.db-wal` files).

## Endpoints

| Method | Route | What it does |
|---|---|---|
| GET | `/rooms` | Returns all rooms |
| GET | `/rooms/available` | Returns the rooms that are free for the given dates and guest count |

### Search for available rooms

```
GET /rooms/available?checkIn=2026-12-10&checkOut=2026-12-15&guests=2
```

Dates use the format `yyyy-MM-dd`. The request is refused with `400 Bad Request` when:

- check-in is in the past
- check-out is not after check-in
- guests is less than 1
- a value is missing or can't be read

## How availability works

A stay occupies the **nights** from check-in up to, but not including, the check-out day. Two stays overlap unless one of them ends on or before the day the other starts:

```csharp
bool aEndsBeforeBStarts = aOut <= bIn;
bool bEndsBeforeAStarts = bOut <= aIn;
bool theyAreApart = aEndsBeforeBStarts || bEndsBeforeAStarts;
return !theyAreApart;
```

The rule was tested separately against seven cases (identical stays, one inside the other, partial overlaps, and back-to-back stays) before it went into the API.

## Project structure

```
StayBooking/
  Program.cs          routes, models, database setup, and booking rules
  wwwroot/
    images/           room photos
  stay.db             SQLite database (created on first run, not committed)
```

## Roadmap

- [ ] `POST /bookings` with validation (room exists, guest details, dates, guest limit, no overlap)
- [ ] Booking total calculated on the server from the number of nights
- [ ] Search page with date pickers and room cards
- [ ] Room details page with a booking form
- [ ] Confirmation page
- [ ] Simple admin page to add rooms and view bookings

## What I practiced

- Designing a data model for rooms and bookings
- Date logic with `DateOnly`, and turning a hard rule into small testable pieces
- Query-string parameters and server-side validation
- Entity Framework Core with SQLite, including seeding data
- Serving static files and images from `wwwroot`+

# StayBooking

A hotel room booking site built with ASP.NET Core. Visitors search for rooms by dates and number of guests, and the API only offers rooms that are free for every night of the stay. Bookings are checked on the server, so two guests can never get the same room on overlapping dates.

The back end is working and tested. The cancel route and the web pages are the next steps.

## Features

- Room catalog with photos, types, prices per night, and guest limits
- Availability search by check-in date, check-out date, and number of guests
- Booking route with validation for the guest details, the dates, the guest count, and the room
- Double-booking protection: a stay can't overlap an existing booking for the same room
- Same-day turnover: a guest can check in on the day another guest checks out
- Booking total calculated on the server from the number of nights and the room's price
- Cancelled bookings don't block a room
- Data stored in SQLite using Entity Framework Core, with sample rooms added on first run

## Tech stack

- C# and ASP.NET Core (minimal API)
- Entity Framework Core with SQLite
- HTML, CSS, and JavaScript for the front end (planned)

## How to run

```
cd StayBooking
dotnet run
```

Open the address shown in the terminal, for example `http://localhost:5004`. The port can differ on your machine.

The database file `stay.db` is created automatically on the first run, and the sample rooms are added when the table is empty. To reset all data, stop the app and delete `stay.db` (and any `stay.db-shm` and `stay.db-wal` files).

## Endpoints

| Method | Route | What it does |
|---|---|---|
| GET | `/rooms` | Returns all rooms |
| GET | `/rooms/available` | Returns the rooms that are free for the given dates and guest count |
| POST | `/bookings` | Creates a booking (JSON body) |

### Search for available rooms

```
GET /rooms/available?checkIn=2026-12-10&checkOut=2026-12-15&guests=2
```

Dates use the format `yyyy-MM-dd`. The request is refused with `400 Bad Request` when check-in is in the past, check-out is not after check-in, guests is less than 1, or a value is missing or can't be read.

### Create a booking

```
POST /bookings
```

Example request (PowerShell):

```powershell
Invoke-RestMethod -Uri http://localhost:5004/bookings -Method Post -ContentType "application/json" -Body '{"roomId":2,"guestName":"Ana Cruz","email":"ana@example.com","checkIn":"2026-12-20","checkOut":"2026-12-23","guests":2}'
```

Example response:

```json
{
  "id": 2,
  "roomId": 2,
  "guestName": "Ana Cruz",
  "email": "ana@example.com",
  "checkIn": "2026-12-20",
  "checkOut": "2026-12-23",
  "guests": 2,
  "status": "Confirmed",
  "totalPrice": 225.0
}
```

The server sets `id`, `status`, `totalPrice`, and the creation time itself, so the client can't choose them.

The request is refused when:

| Problem | Status |
|---|---|
| the guest name or email is missing, or the email is not valid | `400` |
| check-in is in the past, or check-out is not after check-in | `400` |
| guests is less than 1, or more than the room allows | `400` |
| the room is already booked for any night of the stay | `400` |
| the room doesn't exist | `404` |

## How availability works

A stay occupies the **nights** from check-in up to, but not including, the check-out day. Two stays overlap unless one of them ends on or before the day the other starts:

```csharp
bool aEndsBeforeBStarts = aOut <= bIn;
bool bEndsBeforeAStarts = bOut <= aIn;
bool theyAreApart = aEndsBeforeBStarts || bEndsBeforeAStarts;
return !theyAreApart;
```

The rule was tested separately against seven cases (identical stays, one inside the other, partial overlaps, and back-to-back stays) before it went into the API. The booking route uses the same rule written as a database condition, and a full set of booking requests was run against it: overlaps, back-to-back stays, different rooms, and every validation rule.

## Project structure

```
StayBooking/
  Program.cs          routes, models, database setup, and booking rules
  wwwroot/
    images/           room photos
  stay.db             SQLite database (created on first run, not committed)
```

## Roadmap

- [ ] `PUT /bookings/{id}/cancel` and a test that a cancelled booking frees the room
- [ ] Search page with date pickers and room cards
- [ ] Booking form with the server's error messages shown on the page
- [ ] Confirmation view
- [ ] Simple admin page to add rooms and view bookings
- [ ] Deploy it in a test server

## What I practiced

- Designing a data model for rooms and bookings
- Date logic with `DateOnly`, and turning a hard rule into small testable pieces
- Query-string parameters and a JSON body, with server-side validation
- Never trusting the client for values like status and price
- Entity Framework Core with SQLite, including seeding data and translating conditions to database queries
- Testing an API by hand with scripted requests, and reading the results against expected outcomes

## LIMITATIONS

- Due to tokens limitation im limited on what i can learn for now