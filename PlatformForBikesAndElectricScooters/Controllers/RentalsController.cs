using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;
using PlatformForBikesAndElectricScooters.Models.ViewModels;
using PlatformForBikesAndElectricScooters.Services;

namespace PlatformForBikesAndElectricScooters.Controllers;

[Authorize]
public class RentalsController : Controller
{
    private readonly IRentalService rentalService;
    private readonly ApplicationDbContext context;

    public RentalsController(IRentalService rentalService, ApplicationDbContext context)
    {
        this.rentalService = rentalService;
        this.context = context;
    }

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public async Task<IActionResult> Index()
    {
        var rentals = await rentalService.GetUserRentalsAsync(UserId);
        return View(rentals);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rent(int vehicleId)
    {
        var result = await rentalService.StartRentalAsync(UserId, vehicleId);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction("Details", "Vehicles", new { id = vehicleId });
        }

        TempData["Success"] = "Наемът започна. Приятно каране!";
        return RedirectToAction(nameof(Active));
    }

    public async Task<IActionResult> Active()
    {
        var rental = await rentalService.GetActiveRentalAsync(UserId);

        ViewBag.Stations = await context.Stations
            .AsNoTracking()
            .OrderBy(s => s.Name)
            .ToListAsync();

        return View(rental);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(int rentalId, int stationId)
    {
        var result = await rentalService.EndRentalAsync(UserId, rentalId, stationId);
        if (!result.Succeeded)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Active));
        }

        TempData["Success"] = $"Превозното средство е върнато. Цена на наема: {result.Rental!.TotalPrice:0.00} лв.";
        return RedirectToAction(nameof(Active));
    }

    public async Task<IActionResult> Review(int id)
    {
        var rental = await GetReviewableRentalAsync(id);
        if (rental == null)
        {
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Rental = rental;
        return View(new ReviewFormModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Review(int id, ReviewFormModel model)
    {
        var rental = await GetReviewableRentalAsync(id);
        if (rental == null)
        {
            return RedirectToAction(nameof(Index));
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Rental = rental;
            return View(model);
        }

        context.Reviews.Add(new Review
        {
            RentalId = rental.Id,
            Rating = model.Rating!.Value,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            CreatedOn = DateTime.UtcNow,
        });
        await context.SaveChangesAsync();

        TempData["Success"] = "Благодарим за отзива!";
        return RedirectToAction(nameof(Index));
    }

    // Only the owner of a completed rental without a review can leave one.
    private async Task<Rental?> GetReviewableRentalAsync(int rentalId)
    {
        var rental = await context.Rentals
            .Include(r => r.Vehicle)
            .Include(r => r.Review)
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.UserId == UserId);

        if (rental == null || rental.Status != RentalStatus.Completed)
        {
            TempData["Error"] = "Можете да оцените само свой приключен наем.";
            return null;
        }

        if (rental.Review != null)
        {
            TempData["Error"] = "Вече сте оценили този наем.";
            return null;
        }

        return rental;
    }
}
