using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WaterTracker.Application.DTOs.Auth;
using WaterTracker.Application.Interfaces;

namespace WaterTracker.Api.Controllers
{
    [ApiController]
    [Route("api/admin/users")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Policy = "AdminOnly")]
    public class AdminUsersController : ControllerBase
    {
        private readonly IAdminUserService _service;

        public AdminUsersController(IAdminUserService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<UserAdminDto>>> List([FromQuery] string? search, CancellationToken ct)
            => Ok(await _service.ListAsync(search, ct));

        [HttpGet("{id}")]
        public async Task<ActionResult<UserAdminDetailsDto>> Get(string id, CancellationToken ct)
            => Ok(await _service.GetAsync(id, ct));

        public record SetActiveRequest(bool IsActive);

        [HttpPatch("{id}/active")]
        public async Task<IActionResult> SetActive(string id, [FromBody] SetActiveRequest req, CancellationToken ct)
        {
            await _service.SetActiveAsync(id, req.IsActive, ct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id, CancellationToken ct)
        {
            await _service.DeleteAsync(id, ct);
            return NoContent();
        }
    }
}
