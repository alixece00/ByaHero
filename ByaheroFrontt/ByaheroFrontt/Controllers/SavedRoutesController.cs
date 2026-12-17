using ByaheroFrontt.Models;
using Microsoft.AspNetCore.Mvc;
using ByaheroFrontt.Models;

public class SavedRoutesController : Controller
{
    public IActionResult Index()
    {
        var routes = new List<SavedRoute>
        {
            new() { Id = 1, Title = "Sta. Mesa to Quiapo", Badge = "QUIAPO", Vehicle = "Jeepney",
                    Destination = "Quiapo Church", Fare = "₱13–₱18", Duration = "18–25 min" },
            new() { Id = 2, Title = "Cubao to Divisoria", Badge = "CUBAO - DIVISORIA", Vehicle = "Jeepney",
                    Destination = "Tutuban Center", Fare = "₱20–₱25", Duration = "45–65 min" },
            new() { Id = 3, Title = "Legarda to Sta. Mesa", Badge = "STOP & SHOP", Vehicle = "Jeepney",
                    Destination = "Pureza LRT Station", Fare = "₱13–₱15", Duration = "12–20 min" }
        };
        return View(routes);
    }
}