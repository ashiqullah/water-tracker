using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using WaterTracker.Application.DTOs.Auth;
using WaterTracker.Domain.Entities;
using WaterTracker.Infrastructure.Identity;
using WaterTracker.Infrastructure.Persistance;
using WaterTracker.Infrastructure.Services;

namespace WaterTracker.Tests;

public class AdminUserServiceTests
{
    private static (UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager, AppDbContext db)
        CreateIdentityWithInMemoryDb(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        var db = new AppDbContext(options);

        var userStore = new UserStore<ApplicationUser, IdentityRole, AppDbContext>(db);
        var roleStore = new RoleStore<IdentityRole, AppDbContext>(db);

        var identityOptions = Options.Create(new IdentityOptions());
        var userValidators = Array.Empty<IUserValidator<ApplicationUser>>();
        var pwdValidators = Array.Empty<IPasswordValidator<ApplicationUser>>();

        var userLogger = new Mock<ILogger<UserManager<ApplicationUser>>>().Object;
        var roleLogger = new Mock<ILogger<RoleManager<IdentityRole>>>().Object;

        var userManager = new UserManager<ApplicationUser>(
            userStore,
            identityOptions,
            new PasswordHasher<ApplicationUser>(),
            userValidators,
            pwdValidators,
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            null,
            userLogger);

        var roleManager = new RoleManager<IdentityRole>(
            roleStore,
            Array.Empty<IRoleValidator<IdentityRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            roleLogger);

        return (userManager, roleManager, db);
    }

    [Fact]
    public async Task ListAsync_NoSearch_ReturnsAllUsers()
    {
        // Arrange
        var (userManager, _, db) = CreateIdentityWithInMemoryDb(nameof(ListAsync_NoSearch_ReturnsAllUsers));

        var users = new List<ApplicationUser>
        {
            new() { Id = "1", Email = "a@test.com", FullName = "User A", EmailConfirmed = true, IsActive = true },
            new() { Id = "2", Email = "b@test.com", FullName = "User B", EmailConfirmed = false, IsActive = false }
        };

        foreach (var u in users)
        {
            await userManager.CreateAsync(u);
        }

        var service = new AdminUserService(userManager, db);

        // Act
        var result = await service.ListAsync(null, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.IsType<UserAdminDto>(result[0]);
    }

    [Fact]
    public async Task GetAsync_ReturnsDetailsWithRolesAndStats()
    {
        // Arrange
        const string userId = "user-1";
        var (userManager, roleManager, db) = CreateIdentityWithInMemoryDb(nameof(GetAsync_ReturnsDetailsWithRolesAndStats));

        var user = new ApplicationUser
        {
            Id = userId,
            Email = "user@example.com",
            FullName = "Test User",
            EmailConfirmed = true,
            IsActive = true
        };

        await userManager.CreateAsync(user);
        await roleManager.CreateAsync(new IdentityRole("Admin"));
        await userManager.AddToRoleAsync(user, "Admin");

        db.WaterIntakeRecords.AddRange(
            new WaterIntakeRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountMl = 500,
                CreatedAt = DateTime.UtcNow
            },
            new WaterIntakeRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountMl = 700,
                CreatedAt = DateTime.UtcNow
            }
        );
        await db.SaveChangesAsync();

        var service = new AdminUserService(userManager, db);

        // Act
        var details = await service.GetAsync(userId, CancellationToken.None);

        // Assert
        Assert.Equal(userId, details.Id);
        Assert.Equal("Test User", details.FullName);
        Assert.Single(details.Roles);
        Assert.Equal("Admin", details.Roles[0]);
        Assert.Equal(2, details.TotalEntries);
        Assert.Equal(1200, details.TotalMl);
    }

    [Fact]
    public async Task DeleteAsync_RemovesUserWaterRecordsAndDeletesUser()
    {
        // Arrange
        const string userId = "user-1";
        var (userManager, _, db) = CreateIdentityWithInMemoryDb(nameof(DeleteAsync_RemovesUserWaterRecordsAndDeletesUser));

        var user = new ApplicationUser { Id = userId };
        await userManager.CreateAsync(user);

        db.WaterIntakeRecords.AddRange(
            new WaterIntakeRecord
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountMl = 250,
                CreatedAt = DateTime.UtcNow
            },
            new WaterIntakeRecord
            {
                Id = Guid.NewGuid(),
                UserId = "other-user",
                Date = DateOnly.FromDateTime(DateTime.UtcNow),
                AmountMl = 300,
                CreatedAt = DateTime.UtcNow
            }
        );
        await db.SaveChangesAsync();

        var service = new AdminUserService(userManager, db);

        // Act
        await service.DeleteAsync(userId, CancellationToken.None);

        // Assert
        Assert.Equal(1, db.WaterIntakeRecords.Count()); // record for other-user remains
        Assert.Null(await userManager.FindByIdAsync(userId));
    }
}

