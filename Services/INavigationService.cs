
using ByaHero.DTOs;

namespace ByaHero.Services
{
    public interface INavigationService
    {
        Task<NavigationResponseDto> FindRoutesAsync(
            NavigationRequestDto request);
    }
}
