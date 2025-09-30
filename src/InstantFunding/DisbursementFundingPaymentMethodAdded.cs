using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementFundingPaymentMethodAdded : DomainEntityChangedEventBase, IDisbursementProcessingConfigurationEvent
{
    public Guid DisbursementFundingPaymentMethodId { get; }
}