using Eventually.Interfaces.DomainEvents;

namespace InstantFunding;

public class DebitCardPaymentMethodCreated : DomainEntityCreatedEventBase, IDebitCardPaymentMethodEvent
{
    public string CardNumber { get; }
    public string ExpirationDate { get; }
}