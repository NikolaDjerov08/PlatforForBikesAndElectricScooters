using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Areas.Admin.Models;
using PlatformForBikesAndElectricScooters.Data;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DataSeeder.AdminRole)]
public class RentalsController : Controller
{
    private readonly ApplicationDbContext context;

    public RentalsController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index([FromQuery] RentalListViewModel filter)
    {
        if (filter.From > filter.To)
        {
            ModelState.AddModelError(nameof(filter.To), "Крайната дата не може да е преди началната.");
        }

        if (!ModelState.IsValid)
        {
            return View(filter);
        }

        var rentals = context.Rentals
            .Include(r => r.User)
            .Include(r => r.Vehicle)
            .Include(r => r.StartStation)
            .Include(r => r.EndStation)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            rentals = rentals.Where(r =>
                r.User.Email!.Contains(search) ||
                (r.Vehicle.Brand + " " + r.Vehicle.Model).Contains(search));
        }

        if (filter.Status.HasValue)
        {
            rentals = rentals.Where(r => r.Status == filter.Status);
        }

        // Dates are picked in local time, while rentals are stored in UTC.
        if (filter.From.HasValue)
        {
            var from = filter.From.Value.Date.ToUniversalTime();
            rentals = rentals.Where(r => r.StartTime >= from);
        }

        if (filter.To.HasValue)
        {
            var to = filter.To.Value.Date.AddDays(1).ToUniversalTime();
            rentals = rentals.Where(r => r.StartTime < to);
        }

        filter.Rentals = await rentals
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();

        return View(filter);
    }
}
