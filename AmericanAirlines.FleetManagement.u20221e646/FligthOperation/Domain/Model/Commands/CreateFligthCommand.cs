using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.ValueObjects;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;

public record CreateFligthCommand(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    EFligthStatus FligthStatus, 
    DateTime DepartureTime);