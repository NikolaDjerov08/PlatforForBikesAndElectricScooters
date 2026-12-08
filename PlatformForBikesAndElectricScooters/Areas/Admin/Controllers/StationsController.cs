using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Areas.Admin.Models;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DataSeeder.AdminRole)]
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

    public IActionResult Create()
    {
        return View(new StationFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StationFormModel form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }

        var station = new Station();
        Apply(form, station);
        context.Stations.Add(station);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Добавена станция: {station.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var station = await context.Stations.FindAsync(id);
        if (station == null)
        {
            return NotFound();
        }

        return View(new StationFormModel
        {
            Name = station.Name,
            Address = station.Address,
            Latitude = station.Latitude,
            Longitude = station.Longitude,
            Capacity = station.Capacity
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StationFormModel form)
    {
        var station = await context.Stations
            .Include(s => s.Vehicles)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (station == null)
        {
            return NotFound();
        }

        if (form.Capacity < station.Vehicles.Count)
        {
            ModelState.AddModelError(nameof(form.Capacity),
                $"На станцията има {station.Vehicles.Count} превозни средства. Капацитетът не може да е по-малък.");
        }

        if (!ModelState.IsValid)
        {
            return View(form);
        }

        Apply(form, station);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Записана станция: {station.Name}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var station = await context.Stations
            .Include(s => s.Vehicles)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (station == null)
        {
            return NotFound();
        }

        ViewBag.Blocker = await GetDeleteBlockerAsync(station);
        return View(station);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var station = await context.Stations
            .Include(s => s.Vehicles)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (station == null)
        {
            return NotFound();
        }

        var blocker = await GetDeleteBlockerAsync(station);
        if (blocker != null)
        {
            TempData["Error"] = blocker;
            return RedirectToAction(nameof(Index));
        }

        context.Stations.Remove(station);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Изтрита станция: {station.Name}.";
        return RedirectToAction(nameof(Index));
    }

    // A station can be deleted only when it is empty and no rental starts or ends there.
    private async Task<string?> GetDeleteBlockerAsync(Station station)
    {
        if (station.Vehicles.Count > 0)
        {
            return $"На станция {station.Name} има превозни средства. Преместете ги, преди да я изтриете.";
        }

        if (await context.Rentals.AnyAsync(r => r.StartStationId == station.Id || r.EndStationId == station.Id))
        {
            return $"Станция {station.Name} има история на наеми и не може да бъде изтрита.";
        }

        return null;
    }

    private static void Apply(StationFormModel form, Station station)
    {
        station.Name = form.Name.Trim();
        station.Address = form.Address.Trim();
        station.Latitude = form.Latitude;
        station.Longitude = form.Longitude;
        station.Capacity = form.Capacity;
    }
}
