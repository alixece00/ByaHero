using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByaHero.WebAPI.Controllers
{
    [ApiController]
    [Route("api/navigation")]
    public class NavigationController : ControllerBase
    {
        private readonly INavigationService _navigationService;

        public NavigationController(
            INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [HttpPost("find-routes")]
        public async Task<IActionResult> FindRoutes(
            [FromBody] NavigationRequestDto request)
        {
            try
            {
                var result = await _navigationService
                    .FindRoutesAsync(request);

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}