using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;


public static class ModelBuilderExtensions
{
    public static void ApplyAircraftConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Aircraft>().HasKey(a => a.Id);
        builder.Entity<Aircraft>().Property(a => a.Id)
            .HasConversion(
                new StronglyTypedIdConverter<AircraftId, int>(id => id.Value, value => new AircraftId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Aircraft>().Property(a => a.Model).IsRequired();
        builder.Entity<Aircraft>().Property(a => a.TailNumber).IsRequired();
        
        // Value object with two values: its parts become columns of the aircrafts table
        builder.Entity<Aircraft>().OwnsOne(a => a.MaintenancePeriod, period =>
        {
            period.WithOwner().HasForeignKey("Id");
            period.Property(p => p.StartDate).HasColumnName("start_date").IsRequired();
            period.Property(p => p.EndDate).HasColumnName("end_date").IsRequired();
        });
        
        // VALORES QUE NO SE ESCRIBEN EN LA TABLA, SOLO SE LEEN
        
        // Nullable: null means the aircraft has no active flight
        builder.Entity<Aircraft>().Property(a => a.ActiveFlightId);
        
        // Calculated, not persisted
        builder.Entity<Aircraft>().Ignore(a => a.OperationalStatus);
    }    
}