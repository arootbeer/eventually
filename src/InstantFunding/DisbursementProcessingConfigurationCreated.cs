using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementProcessingConfigurationCreated : DomainEntityCreatedEventBase, IDisbursementProcessingConfigurationEvent
{
    public Guid DisbursementProviderId { get; init; }
}