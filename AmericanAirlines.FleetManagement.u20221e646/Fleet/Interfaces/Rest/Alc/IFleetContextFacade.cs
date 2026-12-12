namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Alc;

public interface IFleetContextFacade
{
    /// <summary>Tells whether the aircraft exists.</summary>
    Task<bool> ExistsAircraftByIdAsync(int aircraftId, CancellationToken cancellationToken);

    /// <summary>Tells whether the aircraft's operational status is MaintenanceRequired.</summary>
    Task<bool> RequiresMaintenanceAsync(int aircraftId, CancellationToken cancellationToken);

    /// <summary>Tells whether the aircraft has no active flight.</summary>
    Task<bool> IsReadyForFlightAsync(int aircraftId, CancellationToken cancellationToken);
}