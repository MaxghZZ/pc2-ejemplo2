namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

public record CarrierId
{
    public Guid Value { get; }

    public CarrierId(Guid value)
    {
        if (value == Guid.Empty) throw new ArgumentException("PartyId must not be empty.");
        Value = value;
    }
    private CarrierId(){ }
    public override string ToString() => Value.ToString();
}