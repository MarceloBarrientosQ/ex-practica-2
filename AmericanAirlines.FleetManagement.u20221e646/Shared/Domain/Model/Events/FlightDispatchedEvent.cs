namespace AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Events;

public class FlightDispatchedEvent(int aircraftId, int fligthId, DateTime departureTime ) : IEvent
{
    public int AircraftId { get; } = aircraftId;
    public int FlightId { get; } = fligthId;
    public DateTime DepartureTime { get; } = departureTime;
}