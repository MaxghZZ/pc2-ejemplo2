using System.ComponentModel.DataAnnotations;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;
using Swashbuckle.AspNetCore.Annotations;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Resources;


[SwaggerSchema(Description = "Request payload to create a shipment")]
public record CreateShipmentResource(
    [Required] [SwaggerParameter(Description = "The unique shippo identifier (GUID)")]
    Guid TrackingIdentifier,

    [Required] [SwaggerParameter(Description = "The carrier party identifier (UUID)")]
    Guid CarrierId,

    [Required] [SwaggerParameter(Description = "The start date of the Transit period")]
    DateOnly TransitStartDate,

    [Required] [SwaggerParameter(Description = "The end date of the Transit period")]
    DateOnly TransitEndDate,

    [Required] [SwaggerParameter(Description = "The total monetary value")]
    decimal TotalValue,

    [Required] [SwaggerParameter(Description = "The currency code")]
    string TotalCurrency,

    [SwaggerParameter(Description = "The covenant status (Prepared, In_Transit, Delivered)")]
    ShipmentStatus Status = ShipmentStatus.Prepared,
    
    [SwaggerParameter(Description = "Optional instructions")] 
    string? Instructions = null);
