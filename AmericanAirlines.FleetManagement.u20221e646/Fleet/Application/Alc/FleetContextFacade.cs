using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Queries;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Alc;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.Alc;

public class FleetContextFacade(IAircraftQueryService aircraftQueryService) : IFleetContextFacade
{
    public async Task<bool> ExistsAircraftByIdAsync(int aircraftId, CancellationToken cancellationToken)
    {
        return await FindAsync(aircraftId, cancellationToken) is not null;
    }

    public async Task<bool> RequiresMaintenanceAsync(int aircraftId, CancellationToken cancellationToken)
    {
        var aircraft = await FindAsync(aircraftId, cancellationToken);
        return aircraft?.OperationalStatus == EOperationalStatus.MaintenanceRequired;
    }

    public async Task<bool> IsReadyForFlightAsync(int aircraftId, CancellationToken cancellationToken)
    {
        var aircraft = await FindAsync(aircraftId, cancellationToken);
        return aircraft?.IsReadyForFlight() ?? false;
    }

    private Task<Aircraft?> FindAsync(int aircraftId, CancellationToken cancellationToken) =>
        aircraftQueryService.Handle(new GetAircraftByIdQuery(aircraftId), cancellationToken);
}