using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Entities;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;

public class AircraftAudit : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}