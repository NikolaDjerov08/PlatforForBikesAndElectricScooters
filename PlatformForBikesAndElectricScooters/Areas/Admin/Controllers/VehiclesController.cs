using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Areas.Admin.Models;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DataSeeder.AdminRole)]
public class VehiclesController : Controller
{
    private readonly ApplicationDbContext context;

    public VehiclesController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index()
    {
        var vehicles = await context.Vehicles
            .Include(v => v.Station)
            .AsNoTracking()
            .OrderBy(v => v.Type)
            .ThenBy(v => v.Brand)
            .ToListAsync();

        return View(vehicles);
    }

    public async Task<IActionResult> Create()
    {
        return View(new VehicleFormModel { Stations = await GetStationsAsync() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(VehicleFormModel form)
    {
        await ValidateFormAsync(form, null);
        if (!ModelState.IsValid)
        {
            form.Stations = await GetStationsAsync();
            return View(form);
        }

        var vehicle = new Vehicle();
        Apply(form, vehicle);
        context.Vehicles.Add(vehicle);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Добавено: {vehicle.Brand} {vehicle.Model}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var vehicle = await context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        var form = new VehicleFormModel
        {
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Type = vehicle.Type,
            PricePerHour = vehicle.PricePerHour,
            BatteryLevel = vehicle.BatteryLevel,
            IsAvailable = vehicle.IsAvailable,
            ImageUrl = vehicle.ImageUrl,
            StationId = vehicle.StationId,
            Stations = await GetStationsAsync()
        };

        ViewBag.IsRented = await IsRentedAsync(id);
        return View(form);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, VehicleFormModel form)
    {
        var vehicle = await context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        var isRented = await IsRentedAsync(id);
        if (isRented)
        {
            // The station of a rented vehicle is set when it is returned.
            form.StationId = vehicle.StationId;
        }

        await ValidateFormAsync(form, vehicle);
        if (!ModelState.IsValid)
        {
            form.Stations = await GetStationsAsync();
            ViewBag.IsRented = isRented;
            return View(form);
        }

        Apply(form, vehicle);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Записано: {vehicle.Brand} {vehicle.Model}.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var vehicle = await context.Vehicles
            .Include(v => v.Station)
            .AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle == null)
        {
            return NotFound();
        }

        ViewBag.HasRentals = await context.Rentals.AnyAsync(r => r.VehicleId == id);
        return View(vehicle);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var vehicle = await context.Vehicles.FindAsync(id);
        if (vehicle == null)
        {
            return NotFound();
        }

        // Vehicles with rental history are kept so the history stays correct.
        if (await context.Rentals.AnyAsync(r => r.VehicleId == id))
        {
            TempData["Error"] = "Превозното средство има наеми и не може да бъде изтрито. Маркирайте го като недостъпно.";
            return RedirectToAction(nameof(Index));
        }

        context.Vehicles.Remove(vehicle);
        await context.SaveChangesAsync();

        TempData["Success"] = $"Изтрито: {vehicle.Brand} {vehicle.Model}.";
        return RedirectToAction(nameof(Index));
    }

    private async Task ValidateFormAsync(VehicleFormModel form, Vehicle? existing)
    {
        if (form.Type == VehicleType.Bike)
        {
            form.BatteryLevel = null;
        }
        else if (!form.BatteryLevel.HasValue)
        {
            ModelState.AddModelError(nameof(form.BatteryLevel), "Въведете нивото на батерията за електрическо превозно средство.");
        }

        if (form.StationId.HasValue && form.StationId != existing?.StationId)
        {
            var station = await context.Stations
                .Include(s => s.Vehicles)
                .FirstOrDefaultAsync(s => s.Id == form.StationId.Value);

            if (station == null)
            {
                ModelState.AddModelError(nameof(form.StationId), "Станцията не е намерена.");
            }
            else if (station.Vehicles.Count >= station.Capacity)
            {
                ModelState.AddModelError(nameof(form.StationId), "Станцията е пълна.");
            }
        }
    }

    private static void Apply(VehicleFormModel form, Vehicle vehicle)
    {
        vehicle.Brand = form.Brand.Trim();
        vehicle.Model = form.Model.Trim();
        vehicle.Type = form.Type;
        vehicle.PricePerHour = form.PricePerHour;
        vehicle.BatteryLevel = form.BatteryLevel;
        vehicle.IsAvailable = form.IsAvailable;
        vehicle.ImageUrl = string.IsNullOrWhiteSpace(form.ImageUrl) ? null : form.ImageUrl.Trim();
        vehicle.StationId = form.StationId;
    }

    private Task<bool> IsRentedAsync(int vehicleId)
    {
        return context.Rentals.AnyAsync(r => r.VehicleId == vehicleId && r.Status == RentalStatus.Active);
    }

    private Task<List<Station>> GetStationsAsync()
    {
        return context.Stations.AsNoTracking().OrderBy(s => s.Name).ToListAsync();
    }
}
