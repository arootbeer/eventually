using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementFailed : DomainEntityChangedEventBase, IDisbursementEvent
{
    public string Reason { get; }
}