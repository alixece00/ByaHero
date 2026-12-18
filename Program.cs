using ByaHero.WebAPI.Data;
using ByaHero.WebAPI.Services;
using Microsoft.EntityFrameworkCore;

namespace ByaHero.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Register controllers
            builder.Services.AddControllers();

            // Connect to the ByaHero database
            builder.Services.AddDbContext<ByaHeroDbContext>(options =>
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection")
                )
            );

            builder.Services.AddScoped<ISignageService, SignageService>();
            builder.Services.AddScoped<IOfflineRouteService, OfflineRouteService>();
            builder.Services.AddScoped<IGeofenceService, GeofenceService>();
            builder.Services.AddScoped<INavigationService, NavigationService>();

            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}