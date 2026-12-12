using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Alc;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.CommandServices;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Errors;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Application.Model;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Errors;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Events;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Repositories;
using Cortex.Mediator;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.Internal.CommandServices;

public class FligthCommandService(
    IFlightRepository flightRepository,
    IFleetContextFacade fleetContextFacade,
    IUnitOfWork unitOfWork,
    IMediator mediator) : IFligthCommandService
{
    public async Task<Result<Fligth>> Handle(CreateFligthCommand command, CancellationToken cancellationToken)
    {
        // 1. Ask Fleet through the ACL
        if (!await fleetContextFacade.ExistsAircraftByIdAsync(command.AircraftId, cancellationToken))
            return Result<Fligth>.Failure(FlightOperationsErrors.AircraftNotFound);

        if (await fleetContextFacade.RequiresMaintenanceAsync(command.AircraftId, cancellationToken))
            return Result<Fligth>.Failure(FlightOperationsErrors.AircraftRequiresMaintenance);  

        if (!await fleetContextFacade.IsReadyForFlightAsync(command.AircraftId, cancellationToken))
            return Result<Fligth>.Failure(FlightOperationsErrors.AircraftNotReady);

        // 2. The aggregate checks its own rules
        Fligth flight;
        try
        {
            flight = new Fligth(command);
        }
        catch (ArgumentException exception)
        {
            return Result<Fligth>.Failure(Error.Validation(FlightOperationsErrors.InvalidFlight.Code, exception.Message));
        }

        // 3. Save first: the database generates the id here
        await flightRepository.AddAsync(flight, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        // 4. Publish the event with the real id
        await mediator.PublishAsync(
            new FlightDispatchedEvent(flight.AircraftId, flight.Id, flight.DepartureTime), cancellationToken);

        return Result<Fligth>.Success(flight);
    }
}