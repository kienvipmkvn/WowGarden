using System.ComponentModel.DataAnnotations;

namespace WeatherService.API.Models;

public class WeatherData
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public DateTime Date { get; set; } = DateTime.UtcNow;

    [Required]
    [Range(0, 100)]
    public int Sunlight { get; set; }

    [Required]
    [Range(0, 100)]
    public int Rain { get; set; }

    [Required]
    [Range(-50, 50)]
    public int Temperature { get; set; }
} 