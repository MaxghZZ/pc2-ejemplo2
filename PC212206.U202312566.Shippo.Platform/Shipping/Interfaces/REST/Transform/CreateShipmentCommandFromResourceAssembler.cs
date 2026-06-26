using PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.ValueObjects;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Commands;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;
using PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Resources;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Transform;

public static class CreateShipmentCommandFromResourceAssembler
{
    public static CreateShipmentCommand ToCommandFromResource(
        CreateShipmentResource resource) => new CreateShipmentCommand(
        new ShippoIdentifier(resource.TrackingIdentifier),
        new CarrierId(resource.CarrierId),
        new TransitPeriod(resource.TransitStartDate,resource.TransitEndDate),
        new MonetaryAmount(resource.TotalValue,resource.TotalCurrency),
        resource.Status,
        resource.Instructions
        );
}