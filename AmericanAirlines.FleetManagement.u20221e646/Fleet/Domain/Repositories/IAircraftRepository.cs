using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Repositories;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Repositories;

public interface IAircraftRepository : IBaseRepository<Aircraft>
{
    /// <summary>
    ///     Finds an aircraft by its strongly typed identifier.
    /// </summary>
    Task<Aircraft?> FindByIdAsync(AircraftId id, CancellationToken cancellationToken);
}

