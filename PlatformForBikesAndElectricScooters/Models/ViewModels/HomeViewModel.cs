namespace PlatformForBikesAndElectricScooters.Models.ViewModels;

public class HomeViewModel
{
    public int StationsCount { get; set; }

    public int AvailableVehiclesCount { get; set; }

    public int CompletedRentalsCount { get; set; }

    public double? AverageRating { get; set; }

    public List<StationSummary> Stations { get; set; } = new();

    public record StationSummary(int Id, string Name, string Address, int AvailableVehicles, int Capacity);
}
