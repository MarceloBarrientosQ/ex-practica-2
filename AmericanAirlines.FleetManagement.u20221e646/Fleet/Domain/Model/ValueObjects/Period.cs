namespace AmericanAirlines.FleetManagement.u20221e646.Fleet.Domain.Model.ValueObjects;

public record Period
{
    public DateTime StartDate { get; init; }
    public DateTime EndDate { get; init; }
    
    public Period(){} // EF
    
    public Period(DateTime startDate, DateTime endDate)
    {
        if (endDate < startDate)
            throw new ArgumentException("End date cannot be earlier than start date.");
        
        StartDate = startDate;
        EndDate = endDate;
    }
    
    /// <summary>Tells whether a date falls inside the period.</summary>
    public bool Contains(DateTime date) => date >= StartDate && date <= EndDate;
}