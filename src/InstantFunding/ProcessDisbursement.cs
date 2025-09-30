using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record ProcessDisbursement : CreateEntityCommand
{
    public Guid DisbursementProcessingConfigurationId { get; }

    public string CardNumber { get; }

    public string ExpirationDate { get; }

    public decimal Amount { get; }
}