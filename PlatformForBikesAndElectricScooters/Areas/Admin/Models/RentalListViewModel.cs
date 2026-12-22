using System.ComponentModel.DataAnnotations;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Areas.Admin.Models;

public class RentalListViewModel
{
    [Display(Name = "Търсене")]
    public string? Search { get; set; }

    [Display(Name = "Статус")]
    public RentalStatus? Status { get; set; }

    [Display(Name = "От дата")]
    [DataType(DataType.Date)]
    public DateTime? From { get; set; }

    [Display(Name = "До дата")]
    [DataType(DataType.Date)]
    public DateTime? To { get; set; }

    public List<Rental> Rentals { get; set; } = [];

    public int ActiveCount => Rentals.Count(r => r.Status == RentalStatus.Active);

    public decimal Revenue => Rentals.Sum(r => r.TotalPrice ?? 0);
}
