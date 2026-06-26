namespace PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.ValueObjects;

public record MonetaryAmount
{
    public decimal Value {get;}
    public string Currency {get;}
    
    public MonetaryAmount(decimal value, string currency)
    {
        if (value < decimal.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(value), "Value must be greater than or equal to zero.");

        
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentNullException(
                nameof(currency), "Currency must not be null or blank.");
        
        Value = value;
        Currency = currency;
    }
    private MonetaryAmount() { }

    public MonetaryAmount Multiply(decimal factor) =>
        new MonetaryAmount(Value * factor, Currency);
}