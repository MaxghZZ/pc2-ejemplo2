using Swashbuckle.AspNetCore.Annotations;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Resources;

[SwaggerSchema(Description = "A shipment resource")]
public record ShipmentResource(
    [SwaggerParameter(Description = "The shipment identifier")] 
    long Id,
    
    [SwaggerParameter(Description = "The tracking identifier as string")] 
    string TrackingId,
    
    [SwaggerParameter(Description = "The carrier identifier as string")] 
    string CarrierId,
    
    [SwaggerParameter(Description = "The start date of the transit period as string")] 
    string TransitStartDate,
    
    [SwaggerParameter(Description = "The end date of the transit period as string")] 
    string TransitEndDate,
    
    [SwaggerParameter(Description = "The total monetary value")] 
    decimal MonetaryAmountValue,
    
    [SwaggerParameter(Description = "The currency code")] 
    string MonetaryAmountCurrency);
