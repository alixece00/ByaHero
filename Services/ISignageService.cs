using ByaHero.WebAPI.DTOs;

namespace ByaHero.WebAPI.Services
{
    public interface ISignageService
    {
        Task<SignageResponseDto> DecodeSignageAsync ( // DecodeSignageAsync is the operation's name
            SignageRequestDto request); // the information supplied to the operation. 

        Task<RouteCompatibilityDto> CheckRouteCompatibilityAsync(
            SignageRequestDto request);
    }
}
 // what does async means? i already encountered it but i don't know what it is 