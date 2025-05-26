using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantService.API.Models;

public class Plant
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    [StringLength(100)]
    public string Species { get; set; } = string.Empty;

    [Required]
    public int GrowthStage { get; set; } = 1;

    [Required]
    [Range(0, 100)]
    public int Health { get; set; } = 100;

    [Required]
    public DateTime PlantedAt { get; set; } = DateTime.UtcNow;

    public DateTime? LastWatered { get; set; }

    public DateTime? LastFertilized { get; set; }

    [NotMapped]
    public bool NeedsWater => LastWatered == null || (DateTime.UtcNow - LastWatered.Value).TotalHours >= 24;

    [NotMapped]
    public bool NeedsFertilizer => LastFertilized == null || (DateTime.UtcNow - LastFertilized.Value).TotalDays >= 7;
} 