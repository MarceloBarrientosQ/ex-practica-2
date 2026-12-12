using System.Net.Mime;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Application.QueryServices;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Queries;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Resource;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest.Transform;
using Microsoft.AspNetCore.Mvc;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Interfaces.Rest;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Aircraft")]
public class AircraftController(IAircraftQueryService aircraftQueryService) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Get all aircraft")]
    [EndpointDescription("Returns a list of all aircraft stored in the system.")]
    [ProducesResponseType(typeof(IEnumerable<AircraftResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAircrafts(CancellationToken cancellationToken)
    {
        var aircrafts = await aircraftQueryService.Handle(new GetAllAircraftsQuery(), cancellationToken);
        return Ok(aircrafts.Select(AircraftResourceFromEntityAssembler.ToResourceFromEntity));
    }
}