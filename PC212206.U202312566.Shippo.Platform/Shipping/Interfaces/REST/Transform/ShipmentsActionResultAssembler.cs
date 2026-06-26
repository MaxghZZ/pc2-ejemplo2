using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using PC212206.U202312566.Shippo.Platform.Resources.Errors;
using PC212206.U202312566.Shippo.Platform.Shared.Application.Model;
using PC212206.U202312566.Shippo.Platform.Shared.Interfaces.Rest.ProblemDetails;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Interfaces.REST.Transform;

public static class ShipmentsActionResultAssembler
{
    private static int ToStatusCode(ShipmentError error) =>
        error switch
        {
            ShipmentError.DuplicateTrackingIdentifier => StatusCodes.Status409Conflict,
            ShipmentError.InvalidShipmentData         => StatusCodes.Status400BadRequest,
            ShipmentError.OperationCancelled          => StatusCodes.Status409Conflict,
            ShipmentError.DatabaseError               => StatusCodes.Status500InternalServerError,
            ShipmentError.InternalServerError         => StatusCodes.Status500InternalServerError,
            _                                         => StatusCodes.Status400BadRequest

        };
    
    public static IActionResult ToActionResultFromCreateShipmentResult(
        ControllerBase controller,
        Result<Shipment> result,
        IStringLocalizer<ErrorMessages> errorLocalizer,
        ProblemDetailsFactory problemDetailsFactory,
        Func<Shipment, IActionResult> successAction)
    {
        if (result.IsSuccess) return successAction(result.Value!);

        var statusCode = ToStatusCode((ShipmentError)result.Error!);
        return problemDetailsFactory.CreateProblemDetails(
            controller, statusCode, result.Error, result.Message);
    }
}