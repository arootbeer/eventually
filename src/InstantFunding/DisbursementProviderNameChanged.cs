using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementProviderNameChanged : DomainEntityChangedEventBase, IDisbursementProviderEvent
{
    public string Name { get; }
}