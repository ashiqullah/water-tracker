namespace WaterTracker.Application.DTOs.Auth
{
    public record UserAdminDto(
        string Id,
        string FullName,
        string Email,
        bool EmailConfirmed,
        bool IsActive,
        DateTime? LockoutEndUtc
    );
}
