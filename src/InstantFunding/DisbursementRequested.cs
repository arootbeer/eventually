using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementRequested : DomainEntityCreatedEventBase, IDisbursementEvent
{
    public Guid DisbursementProcessingConfigurationId { get; set; }

    public decimal Amount { get; set; }
    
    public string CardNumber { get; set; }
    
    public string ExpirationDate { get; set; }
}