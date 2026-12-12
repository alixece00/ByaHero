using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ByaHero.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DatabaseTestController : ControllerBase
    {
        private readonly ByaHeroDbContext _context;
        public DatabaseTestController(ByaHeroDbContext context)
        {
            _context = context;
        }

        [HttpGet("routes")]
        public async Task<IActionResult> GetRoutes()
        {
            var routes = await _context.Routes.ToListAsync();
            return Ok(routes);
        }
             
           
    }

}
