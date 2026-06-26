using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PC212206.U202312566.Shippo.Platform.Resources.Errors;
using PC212206.U202312566.Shippo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using PC212206.U202312566.Shippo.Platform.Shipping.Application.CommandServices;
using PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Resources;
using PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Transform;
using Swashbuckle.AspNetCore.Annotations;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST;



[ApiController]
[Route("api/v1/shipments")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Shipments")]
public class ShipmentController(
    IShipmentCommandServices shipmentCommandService,
    IStringLocalizer<ErrorMessages> errorLocalizer,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
    
{


    [HttpPost]
    [SwaggerOperation(
        Summary = "Creates a shipment",
        Description = "Creates a new shipment with the provided data.",
        OperationId = "CreateShipment")]
    [SwaggerResponse(201, "Shipment created successfully.", typeof(ShipmentResource))]
    [SwaggerResponse(400, "Invalid shipment data.")]
    [SwaggerResponse(409, "A shipment with the same tracking identifier already exists.")]
    [SwaggerResponse(500, "An unexpected error occurred.")]
    public async Task<IActionResult> CreateShipment(
        [FromBody] CreateShipmentResource resource,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var command = CreateShipmentCommandFromResourceAssembler
                .ToCommandFromResource(resource);

            var result = await shipmentCommandService
                .Handle(command, cancellationToken);

            return ShipmentsActionResultAssembler
                .ToActionResultFromCreateShipmentResult(
                    this,
                    result,
                    errorLocalizer,
                    problemDetailsFactory,
                    shipment => CreatedAtAction(
                        nameof(CreateShipment),
                        new { id = shipment.Id },
                        ShipmentResourceFromEntityAssembler.ToResourceFromEntity(shipment)));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
}