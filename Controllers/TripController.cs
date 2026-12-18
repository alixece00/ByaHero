using ByaHero.DTOs;
using ByaHero.Models;
using ByaHero.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByaHero.Controllers
{
    public class TripController : Controller
    {
        private readonly INavigationService _navigationService;

        public TripController(INavigationService navigationService)
        {
            _navigationService = navigationService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View("~/Views/Trip/Index.cshtml",
                new NavigationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FindRoutes(NavigationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("~/Views/Trip/Index.cshtml", model);
            }

            try
            {
                var request = new NavigationRequestDto
                {
                    Origin = model.Origin,
                    Destination = model.Destination
                };

                var result = await _navigationService.FindRoutesAsync(request);

                model.IsFound = result.IsFound;
                model.Message = result.Message;
                model.Routes = result.Routes;
            }
            catch (ArgumentException ex)
            {
                model.IsFound = false;
                model.Message = ex.Message;
            }

            return View("~/Views/Trip/Index.cshtml", model);
        }
    }
}
