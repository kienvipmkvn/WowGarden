using System.ComponentModel.DataAnnotations;

namespace NotificationService.API.Models;

public class Notification
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public string Message { get; set; } = string.Empty;

    [Required]
    public bool IsRead { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReadAt { get; set; }

    [Required]
    public NotificationType Type { get; set; }
}

public enum NotificationType
{
    PlantCare,
    WeatherAlert,
    System
} 