using ByaHero.WebAPI.Data;
using ByaHero.WebAPI.DTOs;
using ByaHero.WebAPI.Models;
using ByaHero.WebAPI.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace ByaHero.Tests;

[TestFixture]
public class NavigationServiceTests
{
    private ByaHeroDbContext _context = null!;
    private NavigationService _service = null!;

    [SetUp]
    public async Task Setup()
    {
        var options = new DbContextOptionsBuilder<ByaHeroDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new ByaHeroDbContext(options);

        _context.Districts.Add(new District
        {
            DistrictId = "D01",
            DistrictName = "Manila"
        });

        _context.Routes.Add(new Route
        {
            RouteId = "R01",
            RouteName = "Espana - Quiapo",
            TransportType = "Jeepney",
            OriginDistrict = "D01",
            DestinationDistrict = "D01",
            AvgSpeedKph = 15m,
            BaseFare = 13m,
            PerKmFare = 2m,
            FreeKm = 4m,
            DataStatus = "Sample"
        });

        _context.Stops.AddRange(
            new Stop
            {
                StopId = "S01",
                StopName = "España",
                Aliases = "Espana",
                DistrictId = "D01",
                Latitude = 14.6096000m,
                Longitude = 120.9893000m,
                StopType = "Jeepney",
                DataStatus = "Sample"
            },
            new Stop
            {
                StopId = "S02",
                StopName = "Morayta",
                Aliases = "FEU",
                DistrictId = "D01",
                Latitude = 14.6039000m,
                Longitude = 120.9873000m,
                StopType = "Jeepney",
                DataStatus = "Sample"
            },
            new Stop
            {
                StopId = "S03",
                StopName = "Quiapo",
                Aliases = "Quiapo Church",
                DistrictId = "D01",
                Latitude = 14.5988000m,
                Longitude = 120.9837000m,
                StopType = "Jeepney",
                DataStatus = "Sample"
            }
        );

        _context.Trips.Add(new Trip
        {
            TripId = "T01",
            RouteId = "R01",
            Direction = "Outbound",
            TripHeadsign = "Quiapo"
        });

        _context.TripStops.AddRange(
            new TripStop
            {
                TripId = "T01",
                StopSequence = 1,
                StopId = "S01"
            },
            new TripStop
            {
                TripId = "T01",
                StopSequence = 2,
                StopId = "S02"
            },
            new TripStop
            {
                TripId = "T01",
                StopSequence = 3,
                StopId = "S03"
            }
        );

        _context.Signages.Add(new Signage
        {
            SignageId = "SG01",
            RouteId = "R01",
            SignageText = "QUIAPO",
            Direction = "Outbound",
            IsPrimary = true,
            DataStatus = "Sample"
        });

        await _context.SaveChangesAsync();

        _service = new NavigationService(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    private Task<NavigationResponseDto> FindRoute(
        string origin, string destination)
    {
        return _service.FindRoutesAsync(
            new NavigationRequestDto
            {
                Origin = origin,
                Destination = destination
            });
    }

    [Test]
    public async Task AvailableRoute_ReturnsSuccess()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.IsFound, Is.True);
        Assert.That(result.Routes, Has.Count.EqualTo(1));
    }

    [TestCase("Espana", "Quiapo Church")]
    [TestCase("FEU", "Quiapo")]
    [TestCase("ESPANA", "QUIAPO")]
    [TestCase(" Espana ", " Quiapo ")]
    public async Task ValidAliases_ReturnAvailableRoute(
        string origin, string destination)
    {
        var result = await FindRoute(origin, destination);

        Assert.That(result.IsFound, Is.True);
    }

    [Test]
    public async Task Route_ReturnsCorrectBoardingAndAlighting()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].BoardingStop,
            Is.EqualTo("España"));

        Assert.That(result.Routes[0].AlightingStop,
            Is.EqualTo("Quiapo"));
    }

    [Test]
    public async Task Route_ReturnsCorrectStopSequence()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].Stops,
            Is.EqualTo(new[]
            {
                "España", "Morayta", "Quiapo"
            }));
    }

    [Test]
    public async Task Route_ReturnsCorrectSignage()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].Signages,
            Does.Contain("QUIAPO"));
    }

    [Test]
    public async Task Route_ReturnsCorrectTransportType()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].TransportType,
            Is.EqualTo("Jeepney"));
    }

    [Test]
    public async Task Route_ReturnsCorrectDirection()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].Direction,
            Is.EqualTo("Outbound"));
    }

    [Test]
    public async Task Route_ReturnsCoordinates()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].RouteShape,
            Has.Count.EqualTo(3));
    }

    [Test]
    public async Task Route_ReturnsEstimatedDistance()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].DistanceKm,
            Is.InRange(1.2, 1.5));
    }

    [Test]
    public async Task Route_ReturnsEstimatedTravelTime()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].EstimatedTravelMinutes,
            Is.InRange(4.8, 6.0));
    }

    [Test]
    public async Task Route_ReturnsEstimatedFare()
    {
        var result = await FindRoute("Espana", "Quiapo");

        Assert.That(result.Routes[0].EstimatedFare,
            Is.EqualTo(13m));
    }

    [TestCase("Espana", "Makati")]
    [TestCase("Makati", "Quiapo")]
    [TestCase("Quiapo", "Espana")]
    public async Task UnavailableRoute_ReturnsFalse(
        string origin, string destination)
    {
        var result = await FindRoute(origin, destination);

        Assert.That(result.IsFound, Is.False);
        Assert.That(result.Routes, Is.Empty);
    }

    [TestCase("Espana", "Espana")]
    [TestCase("Quiapo", "QUIAPO")]
    [TestCase("", "Quiapo")]
    [TestCase("Espana", "")]
    [TestCase(" ", "Quiapo")]
    [TestCase("Espana", " ")]
    [TestCase("", "")]
    public void InvalidInput_ThrowsArgumentException(
        string origin, string destination)
    {
        Assert.ThrowsAsync<ArgumentException>(
            async () => await FindRoute(origin, destination));
    }

    [Test]
    public async Task PartialJourney_ReturnsOnlyRelevantStops()
    {
        var result = await FindRoute("Morayta", "Quiapo");

        Assert.That(result.Routes[0].Stops,
            Is.EqualTo(new[] { "Morayta", "Quiapo" }));
    }
}