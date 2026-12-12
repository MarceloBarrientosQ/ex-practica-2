using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Errors;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Errors;

public static class FlightOperationsErrors
{
    public static readonly Error AircraftNotFound =
        Error.NotFound("FlightOperations.AircraftNotFound", "The aircraft was not found.");

    public static readonly Error AircraftRequiresMaintenance =
        Error.Validation("FlightOperations.AircraftRequiresMaintenance", "Aircraft requires maintenance");

    public static readonly Error InvalidFlight =
        Error.Validation("FlightOperations.InvalidFlight", "The flight data is not valid.");
   
    public static readonly Error AircraftNotReady =
        Error.Validation("FlightOperations.AircraftNotReady", "The aircraft is not ready for flight.");
}