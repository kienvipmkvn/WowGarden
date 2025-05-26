using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantService.API.Data;
using PlantService.API.Models;
using PlantService.API.Models.DTOs;
using System.Security.Claims;

namespace PlantService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlantController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PlantController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlantDto>>> GetPlants()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plants = await _context.Plants
            .Where(p => p.UserId == userId)
            .Select(p => MapToDto(p))
            .ToListAsync();

        return plants;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PlantDto>> GetPlant(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plant = await _context.Plants.FindAsync(id);

        if (plant == null || plant.UserId != userId)
        {
            return NotFound();
        }

        return MapToDto(plant);
    }

    [HttpPost]
    public async Task<ActionResult<PlantDto>> CreatePlant(CreatePlantDto createDto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        
        var plant = new Plant
        {
            UserId = userId,
            Species = createDto.Species
        };

        _context.Plants.Add(plant);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetPlant), new { id = plant.Id }, MapToDto(plant));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePlant(Guid id, UpdatePlantDto updateDto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plant = await _context.Plants.FindAsync(id);

        if (plant == null || plant.UserId != userId)
        {
            return NotFound();
        }

        if (updateDto.GrowthStage.HasValue)
            plant.GrowthStage = updateDto.GrowthStage.Value;
        if (updateDto.Health.HasValue)
            plant.Health = updateDto.Health.Value;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id}/water")]
    public async Task<IActionResult> WaterPlant(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plant = await _context.Plants.FindAsync(id);

        if (plant == null || plant.UserId != userId)
        {
            return NotFound();
        }

        plant.LastWatered = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpPost("{id}/fertilize")]
    public async Task<IActionResult> FertilizePlant(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plant = await _context.Plants.FindAsync(id);

        if (plant == null || plant.UserId != userId)
        {
            return NotFound();
        }

        plant.LastFertilized = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePlant(Guid id)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var plant = await _context.Plants.FindAsync(id);

        if (plant == null || plant.UserId != userId)
        {
            return NotFound();
        }

        _context.Plants.Remove(plant);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static PlantDto MapToDto(Plant plant) =>
        new(plant.Id, plant.UserId, plant.Species, plant.GrowthStage, plant.Health,
            plant.PlantedAt, plant.LastWatered, plant.LastFertilized,
            plant.NeedsWater, plant.NeedsFertilizer);
} 