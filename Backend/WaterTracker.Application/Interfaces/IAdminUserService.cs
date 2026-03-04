using WaterTracker.Application.DTOs.Auth;

namespace WaterTracker.Application.Interfaces
{
    public interface IAdminUserService
    {
        Task<IReadOnlyList<UserAdminDto>> ListAsync(string? search, CancellationToken ct);
        Task<UserAdminDetailsDto> GetAsync(string userId, CancellationToken ct);
        Task SetActiveAsync(string userId, bool isActive, CancellationToken ct);
        Task DeleteAsync(string userId, CancellationToken ct);
    }
}
