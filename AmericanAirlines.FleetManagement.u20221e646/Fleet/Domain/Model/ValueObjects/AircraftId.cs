using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.ValueObjects;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;

public readonly record struct AircraftId(int Value) : IEntityId<int>
{
    public static implicit operator int(AircraftId id) => id.Value;
    public static implicit operator AircraftId(int value) => new(value);
    public override string ToString() => Value.ToString();
}