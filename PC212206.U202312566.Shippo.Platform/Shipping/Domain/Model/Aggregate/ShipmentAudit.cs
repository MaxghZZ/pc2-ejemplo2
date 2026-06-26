using PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.Entities;

namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.Aggregate;

public partial class Shipment : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}