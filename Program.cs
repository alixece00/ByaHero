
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

            // Register the signage service
            builder.Services.AddScoped<ISignageService, SignageService>();

            // Register the offline route service
            builder.Services.AddScoped<IOfflineRouteService, OfflineRouteService>();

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
