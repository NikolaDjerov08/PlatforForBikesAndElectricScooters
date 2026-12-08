using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models.ViewModels;

namespace PlatformForBikesAndElectricScooters.Controllers;

public class VehiclesController : Controller
{
    private readonly ApplicationDbContext context;

    public VehiclesController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index([FromQuery] VehicleCatalogViewModel filter)
    {
        var query = context.Vehicles
            .Include(v => v.Station)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(v => v.Brand.Contains(search) || v.Model.Contains(search));
        }

        if (filter.Type.HasValue)
        {
            query = query.Where(v => v.Type == filter.Type.Value);
        }

        if (filter.StationId.HasValue)
        {
            query = query.Where(v => v.StationId == filter.StationId.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(v => v.PricePerHour <= filter.MaxPrice.Value);
        }

        if (filter.OnlyAvailable)
        {
            query = query.Where(v => v.IsAvailable && v.StationId != null);
        }

        filter.Vehicles = await query
            .OrderBy(v => v.PricePerHour)
            .ThenBy(v => v.Brand)
            .ToListAsync();

        filter.Stations = await context.Stations
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(filter);
    }

    public async Task<IActionResult> Details(int id)
    {
        var vehicle = await context.Vehicles
            .Include(v => v.Station)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        ViewBag.Reviews = await context.Reviews
            .Include(r => r.Rental)
                .ThenInclude(r => r.User)
            .AsNoTracking()
            .Where(r => r.Rental.VehicleId == id)
            .OrderByDescending(r => r.CreatedOn)
            .ToListAsync();

        return View(vehicle);
    }
}
