using System.Net.Mime;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Application.CommandServices;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Domain.Model.Commands;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Resource;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest.Transform;
using AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Resource;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Domain.Model.Errors;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AmericanAirlines.FleetManagement.u20221e646.FligthOperation.Interfaces.Rest;

/// <summary>
///     REST endpoints of the FlightOperations bounded context.
/// </summary>
/// <remarks>Marcelo Barrientos Quispe</remarks>
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Flights")]
public class FlightsController(
    IFligthCommandService fligthCommandService,
    ProblemDetailsFactory problemDetailsFactory ,
    IStringLocalizer localizer) : ControllerBase
{
    /// <summary>
    ///     Returns the message in the language of the request, or the original text if there is no translation.
    /// </summary>
    private string Localize(string key, string fallback)
    {
        var text = localizer[key];
        return text.ResourceNotFound ? fallback : text.Value;
    }
    
    /// <summary>
    ///     Registers a flight for an available aircraft.
    /// </summary>
    /// <param name="resource">The flight data.</param>
    /// <param name="cancellationToken">Token to cancel the request.</param>
    /// <returns>The created flight, with its generated id and status.</returns>
    [HttpPost]
    [EndpointSummary("Register a flight")]
    [EndpointDescription("Registers a flight. The aircraft must exist, must not require maintenance and must not have an active flight. DepartureTime uses the format yyyy-MM-dd HH:mm:ss and cannot be later than the current UTC time.")]
    [ProducesResponseType(typeof(FligthResource), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CreateFlight([FromBody] CreateFligthResource resource,
        CancellationToken cancellationToken)
    {
        // 1. Text values of the request → command (400 if they are not valid)
        CreateFligthCommand command;
        try
        {
            command = CreateFligthCommandFromResourceAssembler.ToCommandFromResource(resource);
        }
        catch (ArgumentException exception)
        {
            return problemDetailsFactory.CreateProblemDetails(this, StatusCodes.Status400BadRequest,
                (Enum?)null, Localize(exception.Message, exception.Message));


        }

        // 2. Use case
        var result = await fligthCommandService.Handle(command, cancellationToken);

        // 3. Error → 404 or 400
        if (result.IsFailure)
        {
            var statusCode = result.DomainError.Type == EErrorType.NotFound
                ? StatusCodes.Status404NotFound
                : StatusCodes.Status400BadRequest;
            return problemDetailsFactory.CreateProblemDetails(this, statusCode, (Enum?)null, Localize(result.Message, result.Message));
        }

        // 4. Success → 201 with the created flight
        return StatusCode(StatusCodes.Status201Created,
            FligthResourceFromEntityAssembler.ToResourceFromEntity(result.Value!));
    }
}