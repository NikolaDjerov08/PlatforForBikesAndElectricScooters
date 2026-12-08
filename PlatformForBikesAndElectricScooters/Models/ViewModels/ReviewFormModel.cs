using System.ComponentModel.DataAnnotations;

namespace PlatformForBikesAndElectricScooters.Models.ViewModels;

public class ReviewFormModel
{
    [Required(ErrorMessage = "Изберете оценка.")]
    [Range(1, 5, ErrorMessage = "Оценката трябва да е от 1 до 5.")]
    [Display(Name = "Оценка")]
    public int? Rating { get; set; }

    [MaxLength(1000, ErrorMessage = "Коментарът може да е до 1000 символа.")]
    [Display(Name = "Коментар")]
    public string? Comment { get; set; }
}
