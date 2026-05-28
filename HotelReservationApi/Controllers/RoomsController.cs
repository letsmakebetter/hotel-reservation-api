using HotelReservationApi.Data;
using HotelReservationApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HotelReservationApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(HotelReservationDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetRooms()
    {
        return await context.Rooms
            .AsNoTracking()
            .OrderBy(room => room.RoomNumber)
            .ToListAsync();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Room>> GetRoom(int id)
    {
        var room = await context.Rooms.FindAsync(id);

        if (room is null)
        {
            return NotFound();
        }

        return room;
    }

    [HttpGet("available")]
    public async Task<ActionResult<IEnumerable<Room>>> GetAvailableRooms(
        [FromQuery] DateOnly? checkInDate,
        [FromQuery] DateOnly? checkOutDate)
    {
        if (checkInDate is null || checkOutDate is null)
        {
            return BadRequest("Both checkInDate and checkOutDate are required.");
        }

        if (checkOutDate <= checkInDate)
        {
            return BadRequest("Check-out date must be after check-in date.");
        }

        var availableRooms = await context.Rooms
            .AsNoTracking()
            .Where(room =>
                room.IsAvailable &&
                !room.Reservations.Any(reservation =>
                    reservation.CheckInDate < checkOutDate &&
                    reservation.CheckOutDate > checkInDate))
            .OrderBy(room => room.PricePerNight)
            .ToListAsync();

        return Ok(availableRooms);
    }

    [HttpPost]
    public async Task<ActionResult<Room>> CreateRoom(Room room)
    {
        room.Id = 0;

        context.Rooms.Add(room);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("A room with the same room number already exists.");
        }

        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateRoom(int id, Room room)
    {
        if (id != room.Id)
        {
            return BadRequest("The route id must match the room id.");
        }

        context.Entry(room).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await RoomExists(id))
            {
                return NotFound();
            }

            throw;
        }
        catch (DbUpdateException)
        {
            return Conflict("A room with the same room number already exists.");
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await context.Rooms.FindAsync(id);

        if (room is null)
        {
            return NotFound();
        }

        context.Rooms.Remove(room);

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict("This room cannot be deleted because it has reservations.");
        }

        return NoContent();
    }

    private async Task<bool> RoomExists(int id)
    {
        return await context.Rooms.AnyAsync(room => room.Id == id);
    }
}
