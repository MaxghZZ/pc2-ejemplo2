namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model;

public enum ShipmentError
{
    None,
    DuplicateTrackingIdentifier,
    InvalidShipmentData,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}