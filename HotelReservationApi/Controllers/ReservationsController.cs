using HotelReservationApi.Data;
using HotelReservationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController(HotelReservationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Reservation>>> GetReservations()
    {
        return await context.Reservations
            .AsNoTracking()
            .OrderBy(reservation => reservation.CheckInDate)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reservation>> GetReservation(int id)
    {
        var reservation = await context.Reservations.FindAsync(id);

        if (reservation is null)
        {
            return NotFound();
        }

        return reservation;
    }

    [HttpPost]
    public async Task<ActionResult<Reservation>> CreateReservation(Reservation reservation)
    {
        reservation.Id = 0;

        var validationResult = await ValidateReservation(reservation);
        if (validationResult is not null)
        {
            return validationResult;
        }

        context.Reservations.Add(reservation);
        await context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateReservation(int id, Reservation reservation)
    {
        if (id != reservation.Id)
        {
            return BadRequest("The route id must match the reservation id.");
        }

        var existingReservation = await context.Reservations.FindAsync(id);
        if (existingReservation is null)
        {
            return NotFound();
        }

        var validationResult = await ValidateReservation(reservation, id);
        if (validationResult is not null)
        {
            return validationResult;
        }

        existingReservation.CustomerId = reservation.CustomerId;
        existingReservation.RoomId = reservation.RoomId;
        existingReservation.CheckInDate = reservation.CheckInDate;
        existingReservation.CheckOutDate = reservation.CheckOutDate;
        existingReservation.TotalPrice = reservation.TotalPrice;

        await context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteReservation(int id)
    {
        var reservation = await context.Reservations.FindAsync(id);

        if (reservation is null)
        {
            return NotFound();
        }

        context.Reservations.Remove(reservation);
        await context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<ActionResult?> ValidateReservation(Reservation reservation, int? reservationIdToIgnore = null)
    {
        if (reservation.CheckOutDate <= reservation.CheckInDate)
        {
            return BadRequest("Check-out date must be after check-in date.");
        }

        var customerExists = await context.Customers.AnyAsync(customer => customer.Id == reservation.CustomerId);
        if (!customerExists)
        {
            return BadRequest($"Customer with id {reservation.CustomerId} does not exist.");
        }

        var room = await context.Rooms.FindAsync(reservation.RoomId);
        if (room is null)
        {
            return BadRequest($"Room with id {reservation.RoomId} does not exist.");
        }

        if (!room.IsAvailable)
        {
            return BadRequest("The selected room is not currently available for booking.");
        }

        var roomIsBooked = await context.Reservations.AnyAsync(existingReservation =>
            existingReservation.RoomId == reservation.RoomId &&
            existingReservation.Id != reservationIdToIgnore &&
            existingReservation.CheckInDate < reservation.CheckOutDate &&
            existingReservation.CheckOutDate > reservation.CheckInDate);

        if (roomIsBooked)
        {
            return Conflict("The selected room is already booked for those dates.");
        }

        reservation.TotalPrice = CalculateTotalPrice(room.PricePerNight, reservation.CheckInDate, reservation.CheckOutDate);

        return null;
    }

    private static decimal CalculateTotalPrice(decimal pricePerNight, DateOnly checkInDate, DateOnly checkOutDate)
    {
        var nights = checkOutDate.DayNumber - checkInDate.DayNumber;

        return nights * pricePerNight;
    }
}
