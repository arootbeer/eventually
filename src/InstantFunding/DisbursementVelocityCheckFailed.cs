using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementVelocityCheckFailed : DomainEntityChangedEventBase, IDisbursementProviderEvent
{
    public Guid DisbursementId { get; }
    public decimal DailyVelocityLimit { get; }
    public decimal CurrentVelocityAmount { get; }
    public decimal AttemptedDisbursementAmount { get; }
}