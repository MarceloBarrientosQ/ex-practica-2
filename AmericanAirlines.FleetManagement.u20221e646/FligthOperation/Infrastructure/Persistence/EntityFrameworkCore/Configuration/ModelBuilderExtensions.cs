using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.ValueConverters;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

public static class ModelBuilderExtensions
{
    public static void ConfigureFlightOperation(this ModelBuilder builder)
    {
        builder.Entity<Fligth>().HasKey(f => f.Id);
        builder.Entity<Fligth>().Property(f => f.Id)
            .HasConversion(new StronglyTypedIdConverter<FligthId, int>(id => id.Value, value => new FligthId(value)))
            .IsRequired()
            .ValueGeneratedOnAdd();
        builder.Entity<Fligth>().Property(f => f.AircraftId).IsRequired();
        builder.Entity<Fligth>().Property(f => f.FlightNumber).IsRequired();
        builder.Entity<Fligth>().Property(f => f.PassengerCount).IsRequired();
        builder.Entity<Fligth>().Property(f => f.FligthStatus).IsRequired();
        builder.Entity<Fligth>().Property(f => f.DepartureTime).IsRequired();
    }
}