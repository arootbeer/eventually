using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record CreateDisbursementProvider : CreateEntityCommand
{
    public string RepayOrgId { get; }

    public string IntegratorId {get; }

    public string Name { get; }

    public decimal? DailyVelocityLimit { get; }
}