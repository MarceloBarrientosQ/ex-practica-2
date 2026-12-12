using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.Aggregates;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;
using AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Repositories;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using AmericanAirlines.FleetManagement.u20221e646.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class AircraftRepository(AppDbContext context) : BaseRepository<Aircraft>(context), IAircraftRepository
{
    public async Task<Aircraft?> FindByIdAsync(AircraftId id, CancellationToken cancellationToken)
    {
        return await Context.Set<Aircraft>()
            .FirstOrDefaultAsync(aircraft => aircraft.Id == id, cancellationToken);
    }
}