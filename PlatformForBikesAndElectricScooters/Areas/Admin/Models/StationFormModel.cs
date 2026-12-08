using System.ComponentModel.DataAnnotations;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Models;

public class StationFormModel
{
    [Required(ErrorMessage = "Въведете име.")]
    [MaxLength(100)]
    [Display(Name = "Име")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете адрес.")]
    [MaxLength(200)]
    [Display(Name = "Адрес")]
    public string Address { get; set; } = string.Empty;

    [Range(-90, 90, ErrorMessage = "Географската ширина е между -90 и 90.")]
    [Display(Name = "Географска ширина")]
    public double Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Географската дължина е между -180 и 180.")]
    [Display(Name = "Географска дължина")]
    public double Longitude { get; set; }

    [Range(1, 500, ErrorMessage = "Капацитетът е между 1 и 500.")]
    [Display(Name = "Капацитет")]
    public int Capacity { get; set; } = 10;
}
