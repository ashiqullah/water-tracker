using WaterTracker.Application.DTOs.WaterIntake;
using WaterTracker.Application.Interfaces;
using WaterTracker.Domain.Entities;

namespace WaterTracker.Application.Services
{
 
    public class WaterIntakeService : IWaterIntakeService
    {
        private readonly IWaterIntakeRepository _repo;

        public WaterIntakeService(IWaterIntakeRepository repo)
        {
            _repo = repo;
        }

        public async Task<WaterIntakeDto> CreateAsync(string userId, WaterIntakeCreateRequest req, CancellationToken ct)
        {
            Validate(req.Date, req.AmountMl);

            var record = new WaterIntakeRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = req.Date,
                AmountMl = req.AmountMl,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(record, ct);
            await _repo.SaveChangesAsync(ct);

            return new WaterIntakeDto(record.Id, record.Date, record.AmountMl);
        }

        public async Task<IReadOnlyList<WaterIntakeDto>> GetByDateAsync(string userId, DateOnly date, CancellationToken ct)
        {
            var records = await _repo.GetByDateAsync(userId, date, ct);
            return records
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new WaterIntakeDto(x.Id, x.Date, x.AmountMl))
                .ToList();
        }

        public async Task<IReadOnlyList<DailyTotalDto>> GetRangeTotalsAsync(string userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            if (to < from) throw new ArgumentException("Invalid date range.");

            var records = await _repo.GetRangeAsync(userId, from, to, ct);

            return records
                .GroupBy(x => x.Date)
                .Select(g => new DailyTotalDto(g.Key, g.Sum(x => x.AmountMl)))
                .OrderBy(x => x.Date)
                .ToList();
        }

        public async Task<WaterIntakeDto> UpdateAsync(string userId, Guid id, WaterIntakeUpdateRequest req, CancellationToken ct)
        {
            Validate(req.Date, req.AmountMl);

            var record = await _repo.GetByIdAsync(id, userId, ct);
            if (record is null) throw new KeyNotFoundException("Record not found.");

            record.Date = req.Date;
            record.AmountMl = req.AmountMl;

            await _repo.SaveChangesAsync(ct);

            return new WaterIntakeDto(record.Id, record.Date, record.AmountMl);
        }

        public async Task DeleteAsync(string userId, Guid id, CancellationToken ct)
        {
            var record = await _repo.GetByIdAsync(id, userId, ct);
            if (record is null) return; // idempotent delete

            _repo.Remove(record);
            await _repo.SaveChangesAsync(ct);
        }

        private static void Validate(DateOnly date, int amountMl)
        {
            if (amountMl <= 0) throw new ArgumentException("Amount must be greater than zero.");
            if (amountMl > 20000) throw new ArgumentException("Amount is too large.");
            // optional: prevent future dates if desired
            // if (date > DateOnly.FromDateTime(DateTime.UtcNow)) throw new ArgumentException("Date cannot be in the future.");
        }
    }
}
