using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DisbursementProviderCreated : DomainEntityCreatedEventBase, IDisbursementProviderEvent
{
    public string RepayOrgId { get; }
    public string IntegratorId { get; }
}