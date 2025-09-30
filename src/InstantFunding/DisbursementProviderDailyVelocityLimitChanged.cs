using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementProviderDailyVelocityLimitChanged : DomainEntityChangedEventBase, IDisbursementProviderEvent
{
    public decimal? DailyVelocityLimit { get; }
}