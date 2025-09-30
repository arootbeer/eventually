using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record CreateDisbursementProcessingConfiguration : CreateEntityCommand
{
    public Guid DisbursementProviderId { get; init; }
}