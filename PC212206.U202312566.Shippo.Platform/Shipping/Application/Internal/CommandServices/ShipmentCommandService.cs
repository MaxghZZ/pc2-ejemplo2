using PC212206.U202312566.Shippo.Platform.Resources.Errors;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PC212206.U202312566.Shippo.Platform.Shared.Application.Model;
using PC212206.U202312566.Shippo.Platform.Shared.Domain.Repositories;
using PC212206.U202312566.Shippo.Platform.Shipping.Application.CommandServices;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Commands;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Repositories;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Application.Internal.CommandServices;

public class ShipmentCommandService(
    IShipmentRepository shipmentRepository,
    IUnitOfWork unitOfWork,
    IStringLocalizer<ErrorMessages> localizer)
    : IShipmentCommandServices
{
    public async Task<Result<Shipment>> Handle(
        CreateShipmentCommand command,
        CancellationToken cancellationToken = default
    )
    {
        // Verificar duplicado por TrackinIdentifier
        var existing = await shipmentRepository
            .FindByTrackingIdentifierAsync(command.TrackingIdentifier, cancellationToken);

        if (existing != null)
            return Result<Shipment>.Failure(
                ShipmentError.DuplicateTrackingIdentifier,
                localizer[nameof(ShipmentError.DuplicateTrackingIdentifier)]);
        
        try
        {
            var shipment = new Shipment(command);
            await shipmentRepository.AddAsync(shipment, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Shipment>.Success(shipment);

        }
        catch (OperationCanceledException)
        {
            return Result<Shipment>.Failure(
                ShipmentError.OperationCancelled,
                localizer[nameof(ShipmentError.OperationCancelled)]);
        }
        catch (DbUpdateException)
        {
            return Result<Shipment>.Failure(
                ShipmentError.DatabaseError,
                localizer[nameof(ShipmentError.DatabaseError)]);
        }
        catch (Exception)
        {
            return Result<Shipment>.Failure(
                ShipmentError.InternalServerError,
                localizer[nameof(ShipmentError.InternalServerError)]);
        }

    }
}