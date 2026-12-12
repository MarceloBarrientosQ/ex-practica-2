using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Queries;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Repositories;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.Internal.QueryServices;

public class AircraftQueryService(IAircraftRepository aircraftRepository) : IAircraftQueryService
{
    public async Task<IEnumerable<Aircraft>> Handle(GetAllAircraftsQuery query, CancellationToken cancellationToken = default)
    {
        return await aircraftRepository.ListAsNoTrackingAsync(cancellationToken);
    }
    
    public async Task<Aircraft?> Handle(GetAircraftByIdQuery query, CancellationToken cancellationToken = default)
    {
        return await aircraftRepository.FindByIdAsync(new AircraftId(query.AircraftId), cancellationToken);
    }
}