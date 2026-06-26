using PC212206.U202312566.Shippo.Platform.Shared.Domain.Repositories;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Repositories;

public interface IShipmentRepository:IBaseRepository<Shipment>
{
    Task<Shipment?> FindByTrackingIdentifierAsync(
        ShippoIdentifier TrackingIdentifier,
        CancellationToken cancellationToken = default
    );
}