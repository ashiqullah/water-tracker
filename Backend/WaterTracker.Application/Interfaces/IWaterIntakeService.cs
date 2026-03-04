using WaterTracker.Application.DTOs.WaterIntake;

namespace WaterTracker.Application.Interfaces
{
    public interface IWaterIntakeService
    {
        Task<WaterIntakeDto> CreateAsync(string userId, WaterIntakeCreateRequest req, CancellationToken ct);
        Task<IReadOnlyList<WaterIntakeDto>> GetByDateAsync(string userId, DateOnly date, CancellationToken ct);
        Task<IReadOnlyList<DailyTotalDto>> GetRangeTotalsAsync(string userId, DateOnly from, DateOnly to, CancellationToken ct);
        Task<WaterIntakeDto> UpdateAsync(string userId, Guid id, WaterIntakeUpdateRequest req, CancellationToken ct);
        Task DeleteAsync(string userId, Guid id, CancellationToken ct);
    }
}
