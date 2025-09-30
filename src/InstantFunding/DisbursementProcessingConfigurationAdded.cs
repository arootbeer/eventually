using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementProcessingConfigurationAdded : DomainEntityChangedEventBase, IDisbursementProviderEvent
{
    public Guid DisbursementProcessingConfigurationId { get; }
}