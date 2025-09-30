using Eventually.Interfaces.DomainCommands;
using Eventually.Interfaces.DomainCommands.MessageBuilders.Commands;

namespace InstantFunding;

public record ValidateDisbursement : ChangeEntityCommand
{
    public Guid DisbursementProcessingConfigurationId { get; }
    public decimal Amount { get; }
    public string CardNumber { get; }
    public string ExpirationDate { get; }
    
    public static ValidateDisbursement From(ProcessDisbursement command, Guid id) =>
        ChangeEntityCommandBuilder<ValidateDisbursement>.From(command, id)
            .With(c => c.DisbursementProcessingConfigurationId, command.DisbursementProcessingConfigurationId)
            .With(c => c.Amount, command.Amount)
            .With(c => c.CardNumber, command.CardNumber)
            .With(c => c.ExpirationDate, command.ExpirationDate)
            .Build();
}