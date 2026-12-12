namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Resource;

public record AircraftResource(
    int Id,
    string TailNumber,
    string Model,
    string MaintenanceStartDate,
    string MaintenanceEndDate,
    string OperationalStatus,
    int? ActiveFlightId
    );