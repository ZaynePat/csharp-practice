# Inventory Manager (ASP.NET Core)

A small full-stack inventory app. A C# web API manages a shop's products, and a web page lets you view, add, update, and delete them. Data is stored in an SQLite database, so it stays after the server restarts.

![Inventory page](screenshot.png)

## Features

- Web page with a product table, an add form, and Update and Delete buttons
- REST API with validation and clear error messages
- Low-stock endpoint (quantity of 5 or less)
- Data stored in SQLite using Entity Framework Core

## Tech stack

- C# and ASP.NET Core (minimal API)
- Entity Framework Core with SQLite
- HTML, CSS, and JavaScript (`fetch`) for the front end

## How to run

```
cd ProductApi
dotnet run
```

Open the address shown in the terminal, for example `http://localhost:5146`. The port can differ on your machine.

The database file `inventory.db` is created automatically the first time the app starts.

## Endpoints

| Method | Route | What it does |
|---|---|---|
| GET | `/products` | Returns all products |
| GET | `/products/low` | Returns products with a quantity of 5 or less |
| POST | `/products` | Adds a product (JSON body) |
| PUT | `/products/{name}` | Updates a product's quantity (JSON body) |
| DELETE | `/products/{name}` | Removes a product |

Product names are matched ignoring capital letters.

## Example requests (PowerShell)

Add a product:

```powershell
Invoke-RestMethod -Uri http://localhost:5146/products -Method Post -ContentType "application/json" -Body '{"name":"Eggs","quantity":12,"price":9.5}'
```

Update a quantity:

```powershell
Invoke-RestMethod -Uri http://localhost:5146/products/Eggs -Method Put -ContentType "application/json" -Body '{"name":"Eggs","quantity":3,"price":9.5}'
```

Delete a product:

```powershell
Invoke-RestMethod -Uri http://localhost:5146/products/Eggs -Method Delete
```

## Validation rules

Adding or updating a product is refused with `400 Bad Request` when:

- the name is blank
- the quantity or price is negative
- the name already exists (ignoring capitals)
- the name contains a comma

Updating or deleting a product that does not exist returns `404 Not Found`. The validation runs on the server, so it applies to every client, not only the web page.

## Project structure

```
ProductApi/
  Program.cs        API routes, Product class, and database setup
  wwwroot/
    index.html      the web page (table, form, buttons)
  inventory.db      SQLite database (created on first run, not committed)
```

## What I practiced

- Building REST routes (GET, POST, PUT, DELETE) and returning HTTP status codes
- Validating input on the server
- Storing data with Entity Framework Core and SQLite, including `SaveChanges()` and LINQ queries
- Calling an API from JavaScript with `fetch`, and building a table safely with `textContent`
- Moving the storage from a CSV file to a database without changing the web page

## Possible next steps

- Use migrations instead of `EnsureCreated()`
- Edit a product's name and price, not only the quantity
- Search and sort the table
- Deploy the app online