using Eventually.Interfaces.DomainEvents;
using NodaTime;

namespace InstantFunding;

public class DisbursementVelocityPeriodReset : DomainEntityChangedEventBase, IDisbursementProviderEvent
{
    public Instant NewVelocityPeriodStartTime { get; }
}