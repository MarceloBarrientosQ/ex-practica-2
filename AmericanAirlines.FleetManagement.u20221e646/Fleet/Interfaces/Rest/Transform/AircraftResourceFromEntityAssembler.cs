using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Resource;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Transform;

public static class AircraftResourceFromEntityAssembler
{
    public static AircraftResource ToResourceFromEntity(Aircraft entity) => 
        new(entity.Id, entity.TailNumber, entity.Model, 
            entity.MaintenancePeriod.StartDate.ToString("yyyy-MM-dd"),
            entity.MaintenancePeriod.EndDate.ToString("yyyy-MM-dd"),
            entity.OperationalStatus.ToString(), entity.ActiveFlightId);
}