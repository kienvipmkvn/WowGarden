using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UserService.API.Data;
using UserService.API.Models;
using UserService.API.Models.DTOs;
using UserService.API.Services;

namespace UserService.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly IAuthService _authService;

    public UserController(ApplicationDbContext context, IAuthService authService)
    {
        _context = context;
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterUserDto registerDto)
    {
        if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
        {
            return BadRequest("Email already registered");
        }

        var user = new User
        {
            Email = registerDto.Email,
            PasswordHash = _authService.HashPassword(registerDto.Password),
            DisplayName = registerDto.DisplayName
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _authService.GenerateJwtToken(user);
        return new AuthResponseDto(token, MapToUserProfileDto(user));
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginUserDto loginDto)
    {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
        if (user == null || !_authService.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            return Unauthorized("Invalid email or password");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _authService.GenerateJwtToken(user);
        return new AuthResponseDto(token, MapToUserProfileDto(user));
    }

    [Authorize]
    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileDto>> GetProfile()
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
        {
            return NotFound();
        }

        return MapToUserProfileDto(user);
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<ActionResult<UserProfileDto>> UpdateProfile(UpdateProfileDto updateDto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? throw new UnauthorizedAccessException());
        var user = await _context.Users.FindAsync(userId);
        
        if (user == null)
        {
            return NotFound();
        }

        if (updateDto.DisplayName != null)
            user.DisplayName = updateDto.DisplayName;
        if (updateDto.AvatarUrl != null)
            user.AvatarUrl = updateDto.AvatarUrl;
        if (updateDto.GardenTheme != null)
            user.GardenTheme = updateDto.GardenTheme;

        await _context.SaveChangesAsync();
        return MapToUserProfileDto(user);
    }

    private static UserProfileDto MapToUserProfileDto(User user) =>
        new(user.Id, user.Email, user.DisplayName, user.AvatarUrl, user.GardenTheme, user.CreatedAt, user.LastLoginAt);
} 