using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record ValidateDisbursementVelocity : ChangeEntityCommand
{
    public decimal Amount { get; }
}