using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WeatherService.API.Data;
using WeatherService.API.Models;
using WeatherService.API.Services;

namespace WeatherService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WeatherController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IWeatherGenerator _weatherGenerator;

    public WeatherController(ApplicationDbContext context, IWeatherGenerator weatherGenerator)
    {
        _context = context;
        _weatherGenerator = weatherGenerator;
    }

    [HttpGet("current")]
    public async Task<ActionResult<WeatherData>> GetCurrentWeather()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        
        // Get the most recent weather data for the user
        var weather = await _context.WeatherData
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .FirstOrDefaultAsync();

        // If no weather data exists or it's older than 1 hour, generate new data
        if (weather == null || (DateTime.UtcNow - weather.Date).TotalHours >= 1)
        {
            weather = _weatherGenerator.GenerateWeather(userId);
            _context.WeatherData.Add(weather);
            await _context.SaveChangesAsync();
        }

        return weather;
    }

    [HttpGet("history")]
    public async Task<ActionResult<IEnumerable<WeatherData>>> GetWeatherHistory()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        
        var weatherHistory = await _context.WeatherData
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.Date)
            .Take(24) // Last 24 hours
            .ToListAsync();

        return weatherHistory;
    }
} 