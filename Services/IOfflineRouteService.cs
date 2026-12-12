
using ByaHero.WebAPI.DTOs;

namespace ByaHero.WebAPI.Services
{
    public interface IOfflineRouteService
    {
        Task<DatasetVersionDto> GetDatasetVersionAsync();

        Task<OfflineRouteDatasetDto> GetOfflineRouteDatasetAsync();
    }
}
