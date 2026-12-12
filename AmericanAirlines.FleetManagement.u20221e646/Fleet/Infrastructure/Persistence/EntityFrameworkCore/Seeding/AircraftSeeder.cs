using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Seeding;

public static class AircraftSeeder
{
    private static Aircraft[] InitialAircrafts() =>
    [
        new("N901AA", "Boeing 787-9 Dreamliner", new Period(new DateTime(2026, 1, 1), new DateTime(2027, 12, 31))),
        new("N902AA", "Airbus A321neo",          new Period(new DateTime(2026, 2, 15), new DateTime(2029, 6, 30))),
        new("N903AA", "Boeing 777-300ER",        new Period(new DateTime(2026, 3, 1), new DateTime(2028, 10, 15))),
        new("N904AA", "Boeing 737 MAX 8",        new Period(new DateTime(2026, 5, 10), new DateTime(2030, 5, 10))),
        new("N905AA", "Airbus A319-100",         new Period(new DateTime(2026, 7, 1), new DateTime(2031, 7, 1)))
    ]; 

    public static void Seed(DbContext context)
    {
        var aircraft = context.Set<Aircraft>();
        if(aircraft.Any()) return;
        aircraft.AddRange(InitialAircrafts());
        context.SaveChanges();
    } 
    
    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken = default)
    {
        var aircraft = context.Set<Aircraft>();
        if(await aircraft.AnyAsync(cancellationToken)) return;
        await aircraft.AddRangeAsync(InitialAircrafts(), cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }
}