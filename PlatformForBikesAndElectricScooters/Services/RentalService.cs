using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Data;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Services;

public class RentalService : IRentalService
{
    private readonly ApplicationDbContext context;

    public RentalService(ApplicationDbContext context)
    {
        this.context = context;
    }

    public Task<Rental?> GetActiveRentalAsync(string userId)
    {
        return context.Rentals
            .Include(r => r.Vehicle)
            .Include(r => r.StartStation)
            .FirstOrDefaultAsync(r => r.UserId == userId && r.Status == RentalStatus.Active);
    }

    public Task<List<Rental>> GetUserRentalsAsync(string userId)
    {
        return context.Rentals
            .Include(r => r.Vehicle)
            .Include(r => r.StartStation)
            .Include(r => r.EndStation)
            .Include(r => r.Review)
            .AsNoTracking()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartTime)
            .ToListAsync();
    }

    public async Task<RentalResult> StartRentalAsync(string userId, int vehicleId)
    {
        if (await context.Rentals.AnyAsync(r => r.UserId == userId && r.Status == RentalStatus.Active))
        {
            return RentalResult.Fail("Вече имате активен наем. Върнете превозното средство, преди да наемете друго.");
        }

        var vehicle = await context.Vehicles.FirstOrDefaultAsync(v => v.Id == vehicleId);
        if (vehicle == null)
        {
            return RentalResult.Fail("Превозното средство не е намерено.");
        }

        // A vehicle can be rented only when it is available and parked at a station.
        if (!vehicle.IsAvailable || vehicle.StationId == null)
        {
            return RentalResult.Fail("Превозното средство в момента не е налично.");
        }

        var rental = new Rental
        {
            UserId = userId,
            VehicleId = vehicle.Id,
            StartStationId = vehicle.StationId.Value,
            StartTime = DateTime.UtcNow,
            Status = RentalStatus.Active
        };

        // While rented, the vehicle is not at any station.
        vehicle.StationId = null;

        context.Rentals.Add(rental);
        await context.SaveChangesAsync();

        return RentalResult.Success(rental);
    }

    public async Task<RentalResult> EndRentalAsync(string userId, int rentalId, int endStationId)
    {
        var rental = await context.Rentals
            .Include(r => r.Vehicle)
            .FirstOrDefaultAsync(r => r.Id == rentalId && r.UserId == userId);

        if (rental == null || rental.Status != RentalStatus.Active)
        {
            return RentalResult.Fail("Няма такъв активен наем.");
        }

        var station = await context.Stations
            .Include(s => s.Vehicles)
            .FirstOrDefaultAsync(s => s.Id == endStationId);

        if (station == null)
        {
            return RentalResult.Fail("Станцията не е намерена.");
        }

        if (station.Vehicles.Count >= station.Capacity)
        {
            return RentalResult.Fail("Станцията е пълна. Изберете друга станция.");
        }

        rental.EndTime = DateTime.UtcNow;
        rental.EndStationId = station.Id;
        rental.TotalPrice = CalculatePrice(rental.Vehicle.PricePerHour, rental.EndTime.Value - rental.StartTime);
        rental.Status = RentalStatus.Completed;

        rental.Vehicle.StationId = station.Id;

        await context.SaveChangesAsync();

        return RentalResult.Success(rental);
    }

    // Price per started minute, based on the hourly price; at least one minute is charged.
    public static decimal CalculatePrice(decimal pricePerHour, TimeSpan duration)
    {
        var minutes = Math.Max(1, (int)Math.Ceiling(duration.TotalMinutes));
        return Math.Round(pricePerHour * minutes / 60m, 2, MidpointRounding.AwayFromZero);
    }
}
