using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByaHero.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SignageController : ControllerBase
    {
        private readonly ISignageService _signageService;

        public SignageController(ISignageService signageService)
        {
            _signageService = signageService;
        }

        // Decode signage and display matching routes
        [HttpPost("decode")]
        public async Task<ActionResult<SignageResponseDto>> DecodeSignage(
            [FromBody] SignageRequestDto request)
        {
            var result = await _signageService.DecodeSignageAsync(request);

            return Ok(result);
        }

        // Check whether a route passes the destination
        [HttpPost("check-compatibility")]
        public async Task<ActionResult<RouteCompatibilityDto>> CheckRouteCompatibility(
            [FromBody] SignageRequestDto request)
        {
            var result = await _signageService.CheckRouteCompatibilityAsync(request);

            return Ok(result);
        }
    }
}
