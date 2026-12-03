using System.ComponentModel.DataAnnotations;

namespace PlatformForBikesAndElectricScooters.Models.Enums;

public enum RentalStatus
{
    [Display(Name = "Активен")]
    Active = 1,

    [Display(Name = "Приключен")]
    Completed = 2,

    [Display(Name = "Отказан")]
    Cancelled = 3
}
