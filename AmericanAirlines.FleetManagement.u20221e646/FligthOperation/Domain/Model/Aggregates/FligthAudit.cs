using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Entities;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;

public class FligthAudit : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}