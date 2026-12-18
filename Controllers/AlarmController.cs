using Microsoft.AspNetCore.Mvc;
using Byahero.Models;

namespace Byahero.Controllers;

public class AlarmController : Controller
{
    public IActionResult Index()
    {
        var vm = new AlarmPageViewModel
        {
            Alerts = new List<AlarmItem>
            {
                new() { Id = 2, Title = "Sta. Mesa", Subtitle = "Saved alert", IsOn = false }
            }
        };
        return View(vm);
    }
}
