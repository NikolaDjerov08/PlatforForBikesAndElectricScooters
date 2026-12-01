using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Models.ViewModels;

public class VehicleCatalogViewModel
{
    // Filters, bound from the query string.
    public string? Search { get; set; }

    public VehicleType? Type { get; set; }

    public int? StationId { get; set; }

    public decimal? MaxPrice { get; set; }

    public bool OnlyAvailable { get; set; } = true;

    // Results and data for the filter form.
    public List<Vehicle> Vehicles { get; set; } = new();

    public List<Station> Stations { get; set; } = new();
}
