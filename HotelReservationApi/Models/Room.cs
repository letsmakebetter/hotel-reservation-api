using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HotelReservationApi.Models;

public class Room
{
    public int Id { get; set; }

    [Required]
    [StringLength(20)]
    public string RoomNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Type { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "Price per night must be greater than zero.")]
    public decimal PricePerNight { get; set; }

    public bool IsAvailable { get; set; } = true;

    [JsonIgnore]
    public List<Reservation> Reservations { get; set; } = [];
}
