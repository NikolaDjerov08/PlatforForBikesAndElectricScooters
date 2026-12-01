using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;

namespace PlatformForBikesAndElectricScooters.Controllers;

public class StationsController : Controller
{
    private readonly ApplicationDbContext context;

    public StationsController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index()
    {
        var stations = await context.Stations
            .Include(s => s.Vehicles)
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(stations);
    }

    public async Task<IActionResult> Details(int id)
    {
        var station = await context.Stations
            .Include(s => s.Vehicles)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (station == null)
        {
            return NotFound();
        }

        return View(station);
    }
}
