using ByaHero.WebAPI.DTOs;

namespace ByaHero.WebAPI.Services
{
    public interface INavigationService
    {
        Task<NavigationResponseDto> FindRoutesAsync(
            NavigationRequestDto request);
    }
}