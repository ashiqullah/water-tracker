namespace WaterTracker.Application.DTOs.Auth
{
    public record UserAdminDetailsDto(
        string Id,
        string FullName,
        string Email,
        bool EmailConfirmed,
        bool IsActive,
        IReadOnlyList<string> Roles,
        int TotalEntries,
        int TotalMl
    );
}
