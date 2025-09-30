using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record ValidateDisbursementIsNotDuplicateTransaction : ChangeEntityCommand
{
    public decimal Amount { get; }
    public string CardNumber { get; }
    public string ExpirationDate { get; }
}