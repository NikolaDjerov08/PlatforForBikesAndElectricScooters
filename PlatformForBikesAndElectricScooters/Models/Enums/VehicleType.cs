using System.ComponentModel.DataAnnotations;

namespace PlatformForBikesAndElectricScooters.Models.Enums;

public enum VehicleType
{
    [Display(Name = "Велосипед")]
    Bike = 1,

    [Display(Name = "Електрически велосипед")]
    ElectricBike = 2,

    [Display(Name = "Електрическа тротинетка")]
    ElectricScooter = 3
}
