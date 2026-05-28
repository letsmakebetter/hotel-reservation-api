# HotelReservationApi

HotelReservationApi is a beginner-friendly ASP.NET Core Web API for managing hotel rooms, customers, and reservations. It uses Entity Framework Core with SQLite and includes Swagger UI for exploring and testing the API.

## Features

- CRUD endpoints for rooms, customers, and reservations
- SQLite database configured through Entity Framework Core
- Seed data for sample rooms, customers, and reservations
- Available-room search between check-in and check-out dates
- Automatic reservation total calculation using `nights * room price`
- Basic validation for dates, duplicate room numbers, missing customers, missing rooms, unavailable rooms, and booking overlaps
- Swagger UI available during development

## Technologies

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swashbuckle Swagger

## Project Structure

```text
HotelReservationApi/
  Controllers/
    RoomsController.cs
    CustomersController.cs
    ReservationsController.cs
  Data/
    HotelReservationDbContext.cs
    DbInitializer.cs
  Models/
    Room.cs
    Customer.cs
    Reservation.cs
  Program.cs
  appsettings.json
```

## Getting Started

### Prerequisites

- .NET SDK 10.0 or later

### Run the API

```bash
dotnet restore
dotnet run --project HotelReservationApi/HotelReservationApi.csproj
```

The SQLite database file is created automatically on first run with sample data.

### Open Swagger UI

After starting the API, open:

```text
http://localhost:5062/swagger
```

If your terminal shows a different port, use that port instead.

## API Endpoints

### Rooms

```http
GET /api/rooms
GET /api/rooms/{id}
POST /api/rooms
PUT /api/rooms/{id}
DELETE /api/rooms/{id}
GET /api/rooms/available?checkInDate=2026-06-01&checkOutDate=2026-06-05
```

Example room request:

```json
{
  "roomNumber": "401",
  "type": "Suite",
  "pricePerNight": 229.99,
  "isAvailable": true
}
```

### Customers

```http
GET /api/customers
GET /api/customers/{id}
POST /api/customers
PUT /api/customers/{id}
DELETE /api/customers/{id}
```

Example customer request:

```json
{
  "fullName": "Jordan Smith",
  "email": "jordan.smith@example.com",
  "phone": "+1-555-0199"
}
```

### Reservations

```http
GET /api/reservations
GET /api/reservations/{id}
POST /api/reservations
PUT /api/reservations/{id}
DELETE /api/reservations/{id}
```

Example reservation request:

```json
{
  "customerId": 1,
  "roomId": 1,
  "checkInDate": "2026-06-20",
  "checkOutDate": "2026-06-23"
}
```

`totalPrice` is calculated by the API, so clients do not need to send it.

## Notes

- A room must be marked as available before it can be booked.
- Reservations cannot overlap for the same room.
- Check-out date must be after check-in date.
- Customers and rooms with existing reservations cannot be deleted.
