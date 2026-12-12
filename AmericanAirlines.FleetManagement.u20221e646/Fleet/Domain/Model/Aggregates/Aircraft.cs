using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Aggregates.Internal;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;

public partial class Aircraft : AggregateRoot
{
    
    public AircraftId Id { get; private set; }
    public string Model { get; private set; }
    
    public string TailNumber { get; private set; }
    public Period MaintenancePeriod { get; private set; }
    public int? ActiveFlightId  { get; private set; }
    
    public EOperationalStatus OperationalStatus =>
        MaintenancePeriod.Contains(DateTime.UtcNow)
            ? EOperationalStatus.Available
            : EOperationalStatus.MaintenanceRequired;
    
    
    
    
    protected Aircraft()
    {
        Model = string.Empty;
        TailNumber = string.Empty;
        MaintenancePeriod = new Period();
    }
    
    public Aircraft(string model, string tailNumber, Period maintenancePeriod)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tailNumber);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        ArgumentNullException.ThrowIfNull(maintenancePeriod);

        TailNumber = tailNumber;
        Model = model;
        MaintenancePeriod = maintenancePeriod;
    }
    
    /// <summary>
    ///     False while the aircraft has an active flight (occupied / InFlight).
    /// </summary>
    public bool IsReadyForFlight() => ActiveFlightId is null;

    /// <summary>
    ///     Records the dispatched flight. Idempotent: assigning the same flight twice changes nothing.
    /// </summary>
    public void AssignActiveFlight(int flightId)
    {
        if (ActiveFlightId == flightId) return;
        ActiveFlightId = flightId;
    }
}