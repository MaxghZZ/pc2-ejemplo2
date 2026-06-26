using PC212206.U202312566.Shippo.Platform.Shared.Application.Model;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;
using PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Commands;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Application.CommandServices;

public interface IShipmentCommandServices
{
    Task<Result<Shipment>> Handle(
        CreateShipmentCommand command,
        CancellationToken cancellationToken = default
        );
}