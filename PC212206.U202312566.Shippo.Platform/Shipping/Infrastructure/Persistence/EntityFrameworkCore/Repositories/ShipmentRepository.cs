using Microsoft.EntityFrameworkCore;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using PC212206.U202312566.Shippo.Platform.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Repositories;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class ShipmentRepository(AppDbContext context)
    : BaseRepository<Shipment>(context), IShipmentRepository
{
    public async Task<Shipment?> FindByTrackingIdentifierAsync(
        ShippoIdentifier trackingIdentifier,
        CancellationToken cancellationToken = default) =>
        await Context.Set<Shipment>()
            .FirstOrDefaultAsync(
                c => c.TrackingIdentifier == trackingIdentifier,
                cancellationToken);
}