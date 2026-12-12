using System.Globalization;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Resource;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Transform;

public static class CreateFligthCommandFromResourceAssembler
{
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    ///     Builds the command, converting the text values of the request.
    /// </summary>
    /// <exception cref="ArgumentException">When the status or the departure time are not valid.</exception>
    public static CreateFligthCommand ToCommandFromResource(CreateFligthResource resource)
    {
        // "IN_FLIGHT" works whether the enum value is IN_FLIGHT or InFlight
        var statusText = resource.FligthStatus ?? string.Empty;
        if (int.TryParse(statusText, out _)
            || (!Enum.TryParse<EFligthStatus>(statusText, true, out var status)
                && !Enum.TryParse(statusText.Replace("_", string.Empty), true, out status))
            || !Enum.IsDefined(status))
            throw new ArgumentException("FlightOperations.InvalidFlightStatus");
        if (!DateTime.TryParseExact(resource.DepartureTime, DateTimeFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var departureTime))
            throw new ArgumentException("FlightOperations.InvalidDepartureTimeFormat");
        return new CreateFligthCommand(resource.AircraftId, resource.FlightNumber, resource.PassengerCount,
            status, departureTime);
    }
}