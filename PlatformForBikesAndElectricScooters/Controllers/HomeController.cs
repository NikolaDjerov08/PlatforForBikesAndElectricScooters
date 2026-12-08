using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;
using PlatformForBikesAndElectricScooters.Models.ViewModels;

namespace PlatformForBikesAndElectricScooters.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext context;

    public HomeController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index()
    {
        var model = new HomeViewModel
        {
            StationsCount = await context.Stations.CountAsync(),
            AvailableVehiclesCount = await context.Vehicles.CountAsync(v => v.IsAvailable && v.StationId != null),
            CompletedRentalsCount = await context.Rentals.CountAsync(r => r.Status == RentalStatus.Completed),
            AverageRating = await context.Reviews.AverageAsync(r => (double?)r.Rating),
            Stations = await context.Stations
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .Select(s => new HomeViewModel.StationSummary(
                    s.Id,
                    s.Name,
                    s.Address,
                    s.Vehicles.Count(v => v.IsAvailable),
                    s.Capacity))
                .ToListAsync(),
        };

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
