using Eventually.Domain;
using Eventually.Domain.EventBuilders;
using Eventually.Interfaces.DomainCommands;
using NEventStore.Domain;

namespace InstantFunding;

public class DebitCardPaymentMethod : AggregateBase<DebitCardPaymentMethod, CreateDebitCardPaymentMethod, IDebitCardPaymentMethodEvent>
{
    private string _cardNumber;
    private string _expirationDate;

    private DebitCardPaymentMethod(Guid id) : base(id)
    {
    }

    private DebitCardPaymentMethod(Guid id, IRouteEvents handler) : base(id, handler)
    {
    }

    protected override void InitializeFromCreateCommand(CreateDebitCardPaymentMethod command)
    {
        Raise(
            EntityCreatedEventBuilder<DebitCardPaymentMethodCreated>
                .For(this)
                .From(command)
                .Build()
        );
    }

    public void Apply(DebitCardPaymentMethodCreated e)
    {
        _cardNumber = e.CardNumber;
        _expirationDate = e.ExpirationDate;
    }
}