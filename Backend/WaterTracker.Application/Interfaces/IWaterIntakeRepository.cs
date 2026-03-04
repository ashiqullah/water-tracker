using WaterTracker.Domain.Entities;

namespace WaterTracker.Application.Interfaces
{
    public interface IWaterIntakeRepository
    {
        Task AddAsync(WaterIntakeRecord record, CancellationToken ct);
        Task<WaterIntakeRecord?> GetByIdAsync(Guid id, string userId, CancellationToken ct);
        Task<IReadOnlyList<WaterIntakeRecord>> GetByDateAsync(string userId, DateOnly date, CancellationToken ct);
        Task<IReadOnlyList<WaterIntakeRecord>> GetRangeAsync(string userId, DateOnly from, DateOnly to, CancellationToken ct);
        void Remove(WaterIntakeRecord record);
        Task SaveChangesAsync(CancellationToken ct);
    }
}
