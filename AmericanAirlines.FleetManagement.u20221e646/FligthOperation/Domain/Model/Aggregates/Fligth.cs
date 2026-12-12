using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Aggregates.Internal;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;

public partial class Fligth : AggregateRoot
{
    public FligthId Id { get; private set; }
    public int AircraftId { get; private set; }
    public string FlightNumber { get; private set; }
    public int PassengerCount { get; private set; }
    public EFligthStatus FligthStatus { get; private set; }
    public DateTime DepartureTime { get; private set; }
    
    protected Fligth()
    {
        FlightNumber = string.Empty;
    }

    public Fligth(CreateFligthCommand command)
    {
        
        if (command.AircraftId <= 0) throw new ArgumentException("AircraftId is required.");
        ArgumentException.ThrowIfNullOrWhiteSpace(command.FlightNumber);
        if (command.PassengerCount < 0) throw new ArgumentException("PassengerCount cannot be negative.");
        if (!Enum.IsDefined(command.FligthStatus)) throw new ArgumentException("Invalid flight status.");
        if (command.DepartureTime > DateTime.UtcNow) throw new ArgumentException("FlightOperations.DepartureTimeInFuture");
        AircraftId = command.AircraftId;
        FlightNumber = command.FlightNumber;
        PassengerCount = command.PassengerCount;
        FligthStatus = command.FligthStatus;
        DepartureTime = command.DepartureTime;
    }
}