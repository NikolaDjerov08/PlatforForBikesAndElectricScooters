using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PlatformForBikesAndElectricScooters.Models;

namespace PlatformForBikesAndElectricScooters.Areas.Identity.Pages.Account.Manage;

[Authorize]
public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> userManager;

    public IndexModel(UserManager<ApplicationUser> userManager)
    {
        this.userManager = userManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Въведете име.")]
        [MaxLength(50, ErrorMessage = "Името може да е до 50 символа.")]
        [Display(Name = "Име")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Въведете фамилия.")]
        [MaxLength(50, ErrorMessage = "Фамилията може да е до 50 символа.")]
        [Display(Name = "Фамилия")]
        public string? LastName { get; set; }

        [Phone(ErrorMessage = "Невалиден телефонен номер.")]
        [MaxLength(20, ErrorMessage = "Телефонът може да е до 20 символа.")]
        [Display(Name = "Телефон (по желание)")]
        public string? PhoneNumber { get; set; }
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        Input = new InputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        user.FirstName = Input.FirstName!.Trim();
        user.LastName = Input.LastName!.Trim();
        user.PhoneNumber = Input.PhoneNumber?.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }

        TempData["Success"] = "Профилът е записан.";
        return RedirectToPage();
    }
}
