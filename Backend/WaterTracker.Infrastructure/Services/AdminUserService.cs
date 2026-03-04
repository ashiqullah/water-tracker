using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WaterTracker.Application.DTOs.Auth;
using WaterTracker.Application.Interfaces;
using WaterTracker.Infrastructure.Identity;
using WaterTracker.Infrastructure.Persistance;

namespace WaterTracker.Infrastructure.Services
{
    public class AdminUserService : IAdminUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _db;

        public AdminUserService(UserManager<ApplicationUser> userManager, AppDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        public async Task<IReadOnlyList<UserAdminDto>> ListAsync(string? search, CancellationToken ct)
        {
            var query = _userManager.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(u =>
                    (u.Email ?? "").ToLower().Contains(s) ||
                    (u.FullName ?? "").ToLower().Contains(s));
            }

            var users = await query
                .OrderBy(u => u.Email)
                .Select(u => new UserAdminDto(
                    u.Id,
                    u.FullName,
                    u.Email ?? "",
                    u.EmailConfirmed,
                    u.IsActive,
                    u.LockoutEnd.HasValue ? u.LockoutEnd.Value.UtcDateTime : null
                ))
                .ToListAsync(ct);

            return users;
        }

        public async Task<UserAdminDetailsDto> GetAsync(string userId, CancellationToken ct)
        {
            var user = await _userManager.Users.AsNoTracking()
                .FirstOrDefaultAsync(u => u.Id == userId, ct);

            if (user is null)
                throw new KeyNotFoundException("User not found.");

            var roles = await _userManager.GetRolesAsync(user);

            var totalEntries = await _db.WaterIntakeRecords.AsNoTracking()
                .CountAsync(x => x.UserId == userId, ct);

            var totalMl = await _db.WaterIntakeRecords.AsNoTracking()
                .Where(x => x.UserId == userId)
                .SumAsync(x => (int?)x.AmountMl, ct) ?? 0;

            return new UserAdminDetailsDto(
                user.Id,
                user.FullName,
                user.Email ?? "",
                user.EmailConfirmed,
                user.IsActive,
                roles.ToList(),
                totalEntries,
                totalMl
            );
        }

        public async Task SetActiveAsync(string userId, bool isActive, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                throw new KeyNotFoundException("User not found.");

            user.IsActive = isActive;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        public async Task DeleteAsync(string userId, CancellationToken ct)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user is null) return; // idempotent

            // delete dependent data (water records)
            var records = await _db.WaterIntakeRecords
                .Where(x => x.UserId == userId)
                .ToListAsync(ct);

            _db.WaterIntakeRecords.RemoveRange(records);
            await _db.SaveChangesAsync(ct);

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }
}
