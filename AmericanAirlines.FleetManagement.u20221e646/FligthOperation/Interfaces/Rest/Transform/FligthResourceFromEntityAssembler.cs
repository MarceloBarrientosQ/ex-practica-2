using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Resource;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Transform;

public static class FligthResourceFromEntityAssembler
{
    public static FligthResource ToResourceFromEntity(Fligth entity) =>
        new(entity.Id,
            entity.AircraftId,
            entity.FlightNumber,
            entity.PassengerCount,
            ToStatusText(entity.FligthStatus.ToString()),
            entity.DepartureTime.ToString(CreateFligthCommandFromResourceAssembler.DateTimeFormat));

    /// <summary>Turns InFlight into IN_FLIGHT (and leaves IN_FLIGHT as it is).</summary>
    private static string ToStatusText(string value) =>
        string.Concat(value.Select((letter, index) =>
                index > 0 && char.IsUpper(letter) && char.IsLower(value[index - 1]) ? "_" + letter : letter.ToString()))
            .ToUpperInvariant();
}