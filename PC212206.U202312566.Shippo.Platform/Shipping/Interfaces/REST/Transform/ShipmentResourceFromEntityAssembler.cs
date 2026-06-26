using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Resources;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Transform;

public static class ShipmentResourceFromEntityAssembler
{
    public static ShipmentResource ToResourceFromEntity(Shipment entity) =>
        new ShipmentResource(
            entity.Id,
            entity.TrackingIdentifier.Value.ToString(),
            entity.CarrieId.Value.ToString(),
            entity.TransitPeriod.StartDate.ToString("yyyy-MM-dd"),
            entity.TransitPeriod.EndDate.ToString("yyyy-MM-dd"),
            entity.ShippingCost.Value,
            entity.ShippingCost.Currency
        );
}