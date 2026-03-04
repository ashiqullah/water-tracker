using WaterTracker.Application.DTOs.WaterIntake;
using WaterTracker.Application.Services;
using WaterTracker.Application.Interfaces;
using WaterTracker.Domain.Entities;

namespace WaterTracker.Tests;

public class WaterIntakeServiceTests
{
    private class InMemoryWaterIntakeRepository : IWaterIntakeRepository
    {
        private readonly List<WaterIntakeRecord> _records = new();

        public Task AddAsync(WaterIntakeRecord record, CancellationToken ct)
        {
            _records.Add(record);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<WaterIntakeRecord>> GetByDateAsync(string userId, DateOnly date, CancellationToken ct)
        {
            IReadOnlyList<WaterIntakeRecord> result = _records
                .Where(r => r.UserId == userId && r.Date == date)
                .ToList();

            return Task.FromResult(result);
        }

        public Task<IReadOnlyList<WaterIntakeRecord>> GetRangeAsync(string userId, DateOnly from, DateOnly to, CancellationToken ct)
        {
            IReadOnlyList<WaterIntakeRecord> result = _records
                .Where(r => r.UserId == userId && r.Date >= from && r.Date <= to)
                .ToList();

            return Task.FromResult(result);
        }

        public Task<WaterIntakeRecord?> GetByIdAsync(Guid id, string userId, CancellationToken ct)
        {
            var record = _records.FirstOrDefault(r => r.Id == id && r.UserId == userId);
            return Task.FromResult(record);
        }

        public void Remove(WaterIntakeRecord record)
        {
            _records.Remove(record);
        }

        public Task SaveChangesAsync(CancellationToken ct)
        {
            // In‑memory implementation has nothing to persist
            return Task.CompletedTask;
        }
    }

    [Fact]
    public async Task CreateAsync_WithValidInput_CreatesRecordAndReturnsDto()
    {
        // Arrange
        var repo = new InMemoryWaterIntakeRepository();
        var service = new WaterIntakeService(repo);
        var userId = "user-1";
        var request = new WaterIntakeCreateRequest(DateOnly.FromDateTime(DateTime.UtcNow), 500);
        var ct = CancellationToken.None;

        // Act
        var result = await service.CreateAsync(userId, request, ct);

        // Assert
        Assert.Equal(request.Date, result.Date);
        Assert.Equal(request.AmountMl, result.AmountMl);
    }

    [Fact]
    public async Task GetRangeTotalsAsync_ReturnsAggregatedTotalsPerDay()
    {
        // Arrange
        var repo = new InMemoryWaterIntakeRepository();
        var service = new WaterIntakeService(repo);
        var userId = "user-1";
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var yesterday = today.AddDays(-1);
        var ct = CancellationToken.None;

        // Seed some data
        await repo.AddAsync(new WaterIntakeRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = today,
            AmountMl = 300,
            CreatedAt = DateTime.UtcNow
        }, ct);

        await repo.AddAsync(new WaterIntakeRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = today,
            AmountMl = 700,
            CreatedAt = DateTime.UtcNow
        }, ct);

        await repo.AddAsync(new WaterIntakeRecord
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Date = yesterday,
            AmountMl = 1000,
            CreatedAt = DateTime.UtcNow
        }, ct);

        // Act
        var totals = await service.GetRangeTotalsAsync(userId, yesterday, today, ct);

        // Assert
        Assert.Equal(2, totals.Count);
        var yesterdayTotal = totals.Single(t => t.Date == yesterday);
        var todayTotal = totals.Single(t => t.Date == today);

        Assert.Equal(1000, yesterdayTotal.TotalMl);
        Assert.Equal(1000, todayTotal.TotalMl);
    }

    [Fact]
    public async Task CreateAsync_WithNonPositiveAmount_ThrowsArgumentException()
    {
        // Arrange
        var repo = new InMemoryWaterIntakeRepository();
        var service = new WaterIntakeService(repo);
        var userId = "user-1";
        var request = new WaterIntakeCreateRequest(DateOnly.FromDateTime(DateTime.UtcNow), 0);
        var ct = CancellationToken.None;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(userId, request, ct));
    }
}
