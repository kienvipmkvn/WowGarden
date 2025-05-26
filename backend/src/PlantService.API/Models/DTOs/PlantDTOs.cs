using System.ComponentModel.DataAnnotations;

namespace PlantService.API.Models.DTOs;

public record CreatePlantDto(
    [Required] [StringLength(100)] string Species
);

public record PlantDto(
    Guid Id,
    Guid UserId,
    string Species,
    int GrowthStage,
    int Health,
    DateTime PlantedAt,
    DateTime? LastWatered,
    DateTime? LastFertilized,
    bool NeedsWater,
    bool NeedsFertilizer
);

public record UpdatePlantDto(
    [Range(1, 5)] int? GrowthStage,
    [Range(0, 100)] int? Health
); 