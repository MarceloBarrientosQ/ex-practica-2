using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Queries;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.QueryServices;

public interface IAircraftQueryService
{
    Task<IEnumerable<Aircraft>> Handle(GetAllAircraftsQuery query, CancellationToken cancellationToken = default);
    
    Task<Aircraft?> Handle(GetAircraftByIdQuery query, CancellationToken cancellationToken = default);
}