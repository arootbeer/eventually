using Eventually.Interfaces.DomainCommands;

namespace InstantFunding;

public record CreateDebitCardPaymentMethod : CreateEntityCommand
{
    // ReSharper disable once InconsistentNaming
    public string PAN { get; init; }

    public string ExpirationDate { get; init; }
}