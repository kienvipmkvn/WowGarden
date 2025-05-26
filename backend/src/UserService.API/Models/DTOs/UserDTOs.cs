using System.ComponentModel.DataAnnotations;

namespace UserService.API.Models.DTOs;

public record RegisterUserDto(
    [Required] [EmailAddress] string Email,
    [Required] [MinLength(6)] string Password,
    [Required] [StringLength(50)] string DisplayName
);

public record LoginUserDto(
    [Required] [EmailAddress] string Email,
    [Required] string Password
);

public record UserProfileDto(
    Guid Id,
    string Email,
    string DisplayName,
    string? AvatarUrl,
    string? GardenTheme,
    DateTime CreatedAt,
    DateTime? LastLoginAt
);

public record UpdateProfileDto(
    [StringLength(50)] string? DisplayName,
    string? AvatarUrl,
    string? GardenTheme
);

public record AuthResponseDto(
    string Token,
    UserProfileDto User
); 