using ByaHero.DTOs;
using ByaHero.Models;
using ByaHero.Services;
using Microsoft.AspNetCore.Mvc;

namespace ByaHero.Controllers
{
    public class NavigationController(INavigationService navigationService) : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new NavigationViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FindRoutes(NavigationViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            try
            {
                var request = new NavigationRequestDto
                {
                    Origin = model.Origin,
                    Destination = model.Destination
                };

                var result = await navigationService.FindRoutesAsync(request);

                model.IsFound = result.IsFound;
                model.Message = result.Message;
                model.Routes = result.Routes;
            }
            catch (ArgumentException ex)
            {
                model.IsFound = false;
                model.Message = ex.Message;
            }

            return View("Index", model);
        }
    }
}
