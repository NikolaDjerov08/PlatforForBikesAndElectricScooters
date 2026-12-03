using PlatformForBikesAndElectricScooters.Models;

namespace PlatformForBikesAndElectricScooters.Services;

public interface IRentalService
{
    Task<Rental?> GetActiveRentalAsync(string userId);

    Task<List<Rental>> GetUserRentalsAsync(string userId);

    Task<RentalResult> StartRentalAsync(string userId, int vehicleId);

    Task<RentalResult> EndRentalAsync(string userId, int rentalId, int endStationId);
}

public record RentalResult(bool Succeeded, string? Error = null, Rental? Rental = null)
{
    public static RentalResult Fail(string error) => new(false, error);

    public static RentalResult Success(Rental rental) => new(true, null, rental);
}
