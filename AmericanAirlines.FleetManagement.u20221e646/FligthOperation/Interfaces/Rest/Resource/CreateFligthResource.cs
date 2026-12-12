namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Resource;

public record CreateFligthResource(
    int AircraftId,
    string FlightNumber,
    int PassengerCount,
    string FligthStatus, 
    string DepartureTime);