namespace PC212206.U202312566.Shippo.Platform.Shared.Domain.Model.ValueObjects;

public record TransitPeriod
{
    public DateOnly StartDate { get; init; }
    public DateOnly EndDate { get; init; }
    
    public TransitPeriod(DateOnly startDate, DateOnly endDate)
    {
        if (endDate <= startDate)
        {
            throw new ArgumentException("Start date must be more StartDate");
        }
        StartDate= startDate;
        EndDate = endDate;
    }
    
    // para EF core
    private TransitPeriod(){}
    public bool IsExpired(DateOnly checkDate) => checkDate > EndDate; // 
}