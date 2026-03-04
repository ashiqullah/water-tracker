using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WaterTracker.Application.DTOs.Auth;
using WaterTracker.Application.Interfaces;
using WaterTracker.Infrastructure.Identity;

namespace WaterTracker.Api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signIn;
        private readonly IJwtTokenService _jwt;

        public AuthController(UserManager<ApplicationUser> userManager,
                              SignInManager<ApplicationUser> signIn,
                              IJwtTokenService jwt)
        {
            _userManager = userManager;
            _signIn = signIn;
            _jwt = jwt;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequest req)
        {
            var user = new ApplicationUser { UserName = req.Email, Email = req.Email, FullName = req.FullName };
            var result = await _userManager.CreateAsync(user, req.Password);
            if (!result.Succeeded) return BadRequest(result.Errors.Select(e => e.Description));

            // optional: default role "User"
            await _userManager.AddToRoleAsync(user, "User");

            return Ok();
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
        {
            var user = await _userManager.FindByEmailAsync(req.Email);
            if (user is null) return Unauthorized("Invalid credentials");

            var ok = await _signIn.CheckPasswordSignInAsync(user, req.Password, lockoutOnFailure: true);
            if (!ok.Succeeded) return Unauthorized("Invalid credentials");

            var roles = await _userManager.GetRolesAsync(user);
            var token = _jwt.CreateToken(
       user.Id,
       user.Email ?? string.Empty,
       user.FullName ?? string.Empty,
       roles.ToList()
   );

            return Ok(token);
        }
    }
}
