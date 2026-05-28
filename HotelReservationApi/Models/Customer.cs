using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HotelReservationApi.Models;

public class Customer
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Phone { get; set; } = string.Empty;

    [JsonIgnore]
    public List<Reservation> Reservations { get; set; } = [];
}
