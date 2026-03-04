using WaterTracker.Application.DTOs.Auth;

namespace WaterTracker.Application.Interfaces
{


    public interface IJwtTokenService
    {
        AuthResponse CreateToken(
            string userId,
            string email,
            string fullName,
            IReadOnlyCollection<string> roles
        );
    }
}
