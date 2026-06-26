namespace PC212206.U202312566.Shippo.Platform.Shipping.Domain.Model.ValueObjects;

public record ShippoIdentifier
{
    public Guid Value { get; }
    
    public ShippoIdentifier(Guid value)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("CapBaseIdentifier must not be empty");
        Value = value;
    }
    
    private ShippoIdentifier (){ }
    public override string ToString() => Value.ToString();
}