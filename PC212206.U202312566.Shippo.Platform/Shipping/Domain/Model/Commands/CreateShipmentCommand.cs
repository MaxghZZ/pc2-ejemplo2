using PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.ValueObjects;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Commands;

public record CreateShipmentCommand(
    ShippoIdentifier TrackingIdentifier,
    CarrierId CarrieId,
    TransitPeriod TransitPeriod,
    MonetaryAmount ShippingCost,
    ShipmentStatus Status,
    string? Instructions
    );