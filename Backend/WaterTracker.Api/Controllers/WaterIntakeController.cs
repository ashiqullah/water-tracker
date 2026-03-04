using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using WaterTracker.Application.DTOs.WaterIntake;
using WaterTracker.Application.Interfaces;

namespace WaterTracker.Api.Controllers
{
    [ApiController]
    [Route("api/water-intake")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class WaterIntakeController : ControllerBase
    {
        private readonly IWaterIntakeService _service;
        public WaterIntakeController(IWaterIntakeService service) => _service = service;

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub)
            ?? throw new UnauthorizedAccessException();
        [HttpPost]
        public async Task<ActionResult<WaterIntakeDto>> Create([FromBody] WaterIntakeCreateRequest req, CancellationToken ct)
            => Ok(await _service.CreateAsync(UserId, req, ct));

        [HttpGet("by-date")]
        public async Task<ActionResult<IReadOnlyList<WaterIntakeDto>>> GetByDate([FromQuery] DateOnly date, CancellationToken ct)
            => Ok(await _service.GetByDateAsync(UserId, date, ct));

        [HttpGet("totals")]
        public async Task<ActionResult<IReadOnlyList<DailyTotalDto>>> Totals([FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct)
            => Ok(await _service.GetRangeTotalsAsync(UserId, from, to, ct));

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<WaterIntakeDto>> Update(Guid id, [FromBody] WaterIntakeUpdateRequest req, CancellationToken ct)
            => Ok(await _service.UpdateAsync(UserId, id, req, ct));

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        {
            await _service.DeleteAsync(UserId, id, ct);
            return NoContent();
        }
    }
}
