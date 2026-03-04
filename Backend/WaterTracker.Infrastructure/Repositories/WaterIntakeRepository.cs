using Microsoft.EntityFrameworkCore;
using WaterTracker.Application.Interfaces;
using WaterTracker.Domain.Entities;
using WaterTracker.Infrastructure.Persistance;

namespace WaterTracker.Infrastructure.Repositories
{
    public class WaterIntakeRepository : IWaterIntakeRepository
    {
        private readonly AppDbContext _db;

        public WaterIntakeRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task AddAsync(WaterIntakeRecord record, CancellationToken ct)
            => await _db.WaterIntakeRecords.AddAsync(record, ct);

        public async Task<WaterIntakeRecord?> GetByIdAsync(Guid id, string userId, CancellationToken ct)
            => await _db.WaterIntakeRecords
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId, ct);

        public async Task<IReadOnlyList<WaterIntakeRecord>> GetByDateAsync(string userId, DateOnly date, CancellationToken ct)
            => await _db.WaterIntakeRecords
                .Where(x => x.UserId == userId && x.Date == date)
                .ToListAsync(ct);

        public async Task<IReadOnlyList<WaterIntakeRecord>> GetRangeAsync(string userId, DateOnly from, DateOnly to, CancellationToken ct)
            => await _db.WaterIntakeRecords
                .Where(x => x.UserId == userId && x.Date >= from && x.Date <= to)
                .ToListAsync(ct);

        public void Remove(WaterIntakeRecord record)
            => _db.WaterIntakeRecords.Remove(record);

        public async Task SaveChangesAsync(CancellationToken ct)
            => await _db.SaveChangesAsync(ct);
    }
}
