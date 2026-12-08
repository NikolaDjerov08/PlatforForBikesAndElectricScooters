using System.ComponentModel.DataAnnotations;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Models;

public class VehicleFormModel
{
    [Required(ErrorMessage = "Въведете марка.")]
    [MaxLength(50)]
    [Display(Name = "Марка")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Въведете модел.")]
    [MaxLength(100)]
    [Display(Name = "Модел")]
    public string Model { get; set; } = string.Empty;

    [Display(Name = "Тип")]
    public VehicleType Type { get; set; } = VehicleType.Bike;

    [Range(0.01, 1000, ErrorMessage = "Цената трябва да е между 0.01 и 1000 лв.")]
    [Display(Name = "Цена на час (лв.)")]
    public decimal PricePerHour { get; set; }

    [Range(0, 100, ErrorMessage = "Батерията е между 0 и 100%.")]
    [Display(Name = "Батерия (%)")]
    public int? BatteryLevel { get; set; }

    [Display(Name = "Наличен за наемане")]
    public bool IsAvailable { get; set; } = true;

    [MaxLength(500)]
    [Url(ErrorMessage = "Въведете валиден адрес.")]
    [Display(Name = "Снимка (адрес)")]
    public string? ImageUrl { get; set; }

    [Display(Name = "Станция")]
    public int? StationId { get; set; }

    public List<Station> Stations { get; set; } = new();
}
