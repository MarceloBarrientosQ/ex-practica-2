using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.ValueObjects;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.ValueObjects;

public record struct FligthId(int Value) : IEntityId<int>
{
    public static implicit operator int(FligthId id) => id.Value;
    public static implicit operator FligthId(int value) => new(value);
    public override string ToString() => Value.ToString();
}