using AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Seeding;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Application database context for the Learning Center Platform
/// </summary>
/// <param name="options">
///     The options for the database context
/// </param>
public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        // Audit timestamps for all IAuditableEntity implementations
        builder.AddInterceptors(new AuditableEntityInterceptor());

        // Initial aircrafts of the Fleet bounded context
        builder.UseSeeding((context, _) => AircraftSeeder.Seed(context))
            .UseAsyncSeeding((context, _, cancellationToken) => AircraftSeeder.SeedAsync(context, cancellationToken));

        base.OnConfiguring(builder);
    }

    /// <summary>
    ///     On creating the database model
    /// </summary>
    /// <remarks>
    ///     This method is used to create the database model for the application.
    /// </remarks>
    /// <param name="builder">
    ///     The model builder for the database context
    /// </param>
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        // FlightOperation Context
        builder.ConfigureFlightOperation();
        
        // Fleet Context
        builder.ApplyAircraftConfiguration();
        
        // General Naming Convention for the database objects
        builder.UseSnakeCaseNamingConvention();
    }
}