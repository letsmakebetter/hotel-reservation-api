using HotelReservationApi.Models;

namespace HotelReservationApi.Data;

public static class DbInitializer
{
    public static void Initialize(HotelReservationDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Rooms.Any())
        {
            return;
        }

        var rooms = new List<Room>
        {
            new() { RoomNumber = "101", Type = "Single", PricePerNight = 89.00m, IsAvailable = true },
            new() { RoomNumber = "102", Type = "Double", PricePerNight = 129.00m, IsAvailable = true },
            new() { RoomNumber = "201", Type = "Deluxe Suite", PricePerNight = 249.00m, IsAvailable = true },
            new() { RoomNumber = "202", Type = "Family", PricePerNight = 179.00m, IsAvailable = true },
            new() { RoomNumber = "301", Type = "Penthouse", PricePerNight = 399.00m, IsAvailable = false }
        };

        var customers = new List<Customer>
        {
            new() { FullName = "Alice Johnson", Email = "alice.johnson@example.com", Phone = "+1-555-0101" },
            new() { FullName = "Mark Rivera", Email = "mark.rivera@example.com", Phone = "+1-555-0102" }
        };

        context.Rooms.AddRange(rooms);
        context.Customers.AddRange(customers);
        context.SaveChanges();

        var reservations = new List<Reservation>
        {
            CreateReservation(customers[0], rooms[1], new DateOnly(2026, 6, 10), new DateOnly(2026, 6, 13)),
            CreateReservation(customers[1], rooms[2], new DateOnly(2026, 6, 15), new DateOnly(2026, 6, 17))
        };

        context.Reservations.AddRange(reservations);
        context.SaveChanges();
    }

    private static Reservation CreateReservation(Customer customer, Room room, DateOnly checkInDate, DateOnly checkOutDate)
    {
        var nights = checkOutDate.DayNumber - checkInDate.DayNumber;

        return new Reservation
        {
            CustomerId = customer.Id,
            RoomId = room.Id,
            CheckInDate = checkInDate,
            CheckOutDate = checkOutDate,
            TotalPrice = nights * room.PricePerNight
        };
    }
}
