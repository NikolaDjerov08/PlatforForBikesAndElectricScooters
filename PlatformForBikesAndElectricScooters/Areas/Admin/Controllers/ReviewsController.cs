using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(Roles = DataSeeder.AdminRole)]
public class ReviewsController : Controller
{
    private readonly ApplicationDbContext context;

    public ReviewsController(ApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<IActionResult> Index()
    {
        var reviews = await ReviewsWithDetails()
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedOn)
            .ToListAsync();

        return View(reviews);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var review = await ReviewsWithDetails()
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        return review == null ? NotFound() : View(review);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var review = await context.Reviews.FindAsync(id);
        if (review == null)
        {
            return NotFound();
        }

        // Only the review is removed; the rental stays in the history.
        context.Reviews.Remove(review);
        await context.SaveChangesAsync();

        TempData["Success"] = "Отзивът е изтрит.";
        return RedirectToAction(nameof(Index));
    }

    private IQueryable<Review> ReviewsWithDetails()
    {
        return context.Reviews
            .Include(r => r.Rental)
                .ThenInclude(r => r.User)
            .Include(r => r.Rental)
                .ThenInclude(r => r.Vehicle);
    }
}
