using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PlatformForBikesAndElectricScooters.Models;
using PlatformForBikesAndElectricScooters.Models.Enums;

namespace PlatformForBikesAndElectricScooters.Data;

public static class DataSeeder
{
    public const string AdminRole = "Administrator";
    public const string UserRole = "User";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;

        var context = provider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        await SeedRolesAsync(provider.GetRequiredService<RoleManager<IdentityRole>>());
        await SeedAdminAsync(
            provider.GetRequiredService<UserManager<ApplicationUser>>(),
            provider.GetRequiredService<IConfiguration>());
        await SeedStationsAndVehiclesAsync(context);
    }

    private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in new[] { AdminRole, UserRole })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }

    // The admin account is read from configuration (user secrets in development),
    // so no password is stored in the code or the repository.
    private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration)
    {
        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            return;
        }

        if (await userManager.FindByEmailAsync(email) != null)
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            FirstName = "Администратор"
        };

        var result = await userManager.CreateAsync(admin, password);
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, AdminRole);
        }
    }

    private static async Task SeedStationsAndVehiclesAsync(ApplicationDbContext context)
    {
        if (await context.Stations.AnyAsync())
        {
            return;
        }

        var ndk = new Station { Name = "НДК", Address = "пл. „България“ 1, София", Latitude = 42.6847, Longitude = 23.3190, Capacity = 20 };
        var serdika = new Station { Name = "Сердика", Address = "бул. „Княгиня Мария Луиза“ 2, София", Latitude = 42.6977, Longitude = 23.3219, Capacity = 15 };
        var southPark = new Station { Name = "Южен парк", Address = "бул. „Витоша“ 100, София", Latitude = 42.6680, Longitude = 23.3060, Capacity = 12 };
        var borisova = new Station { Name = "Борисова градина", Address = "бул. „Цариградско шосе“ 1, София", Latitude = 42.6830, Longitude = 23.3400, Capacity = 18 };
        var studentski = new Station { Name = "Студентски град", Address = "ул. „Акад. Стефан Младенов“ 1, София", Latitude = 42.6510, Longitude = 23.3480, Capacity = 10 };

        context.Stations.AddRange(ndk, serdika, southPark, borisova, studentski);

        context.Vehicles.AddRange(
            new Vehicle { Brand = "Cube", Model = "Nature EXC", Type = VehicleType.Bike, PricePerHour = 3.00m, Station = ndk },
            new Vehicle { Brand = "Trek", Model = "FX 2", Type = VehicleType.Bike, PricePerHour = 3.00m, Station = serdika },
            new Vehicle { Brand = "Giant", Model = "Escape 3", Type = VehicleType.Bike, PricePerHour = 2.50m, Station = studentski },
            new Vehicle { Brand = "Cube", Model = "Kathmandu Hybrid", Type = VehicleType.ElectricBike, PricePerHour = 6.00m, BatteryLevel = 90, Station = ndk },
            new Vehicle { Brand = "Specialized", Model = "Turbo Vado", Type = VehicleType.ElectricBike, PricePerHour = 7.00m, BatteryLevel = 75, Station = borisova },
            new Vehicle { Brand = "Xiaomi", Model = "Electric Scooter 4 Pro", Type = VehicleType.ElectricScooter, PricePerHour = 5.00m, BatteryLevel = 100, Station = serdika },
            new Vehicle { Brand = "Segway", Model = "Ninebot Max G2", Type = VehicleType.ElectricScooter, PricePerHour = 5.50m, BatteryLevel = 64, Station = southPark },
            new Vehicle { Brand = "Segway", Model = "Ninebot F2", Type = VehicleType.ElectricScooter, PricePerHour = 4.50m, BatteryLevel = 38, Station = borisova });

        await context.SaveChangesAsync();
    }
}
