using PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.ValueObjects;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Commands;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;

public partial class Shipment
{
    public int Id { get; private set; }
    public ShippoIdentifier TrackingIdentifier { get; private set; }
    public CarrierId CarrieId { get; private set; }
    public TransitPeriod TransitPeriod { get; private set; }
    public MonetaryAmount ShippingCost  {get; private set; }
    public ShipmentStatus Status { get; private set; }
    public string? Instructions{get; private set; }

    protected Shipment()
    {
        TrackingIdentifier = null!;
        CarrieId = null!;
        TransitPeriod = null!;
        ShippingCost = null!;
    }

    public Shipment(CreateShipmentCommand command)
    {
        ArgumentNullException.ThrowIfNull(command);
        TrackingIdentifier = command.TrackingIdentifier;
        CarrieId = command.CarrieId;
        TransitPeriod = command.TransitPeriod;
        ShippingCost = command.ShippingCost;
        Status = command.Status;
        Instructions = command.Instructions;

    }
}