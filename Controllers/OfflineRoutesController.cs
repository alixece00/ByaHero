
using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByaHero.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfflineRoutesController : ControllerBase
    {
        private readonly IOfflineRouteService _offlineRouteService;

        public OfflineRoutesController(
            IOfflineRouteService offlineRouteService)
        {
            _offlineRouteService = offlineRouteService;
        }

        // Retrieves the current dataset version.
        [HttpGet("version")]
        public async Task<ActionResult<DatasetVersionDto>> GetDatasetVersion()
        {
            var result = await _offlineRouteService.GetDatasetVersionAsync();

            return Ok(result);
        }

        // Downloads the complete offline route dataset.
        [HttpGet("download")]
        public async Task<ActionResult<OfflineRouteDatasetDto>> DownloadDataset()
        {
            var result = await _offlineRouteService.GetOfflineRouteDatasetAsync();

            return Ok(result);
        }
    }
}
