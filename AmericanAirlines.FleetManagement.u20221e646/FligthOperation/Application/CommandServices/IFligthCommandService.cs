using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Application.Model;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.CommandServices;

public interface IFligthCommandService
{
    Task<Result<Fligth>> Handle(CreateFligthCommand command, CancellationToken cancellationToken);
}