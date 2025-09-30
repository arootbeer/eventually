using Eventually.Domain;
using Eventually.Domain.EventBuilders;
using NEventStore.Domain;

namespace InstantFunding;

public class DisbursementProcessingConfiguration : AggregateBase<DisbursementProcessingConfiguration, CreateDisbursementProcessingConfiguration, IDisbursementProcessingConfigurationEvent>
{
    private Guid _disbursementProviderId;

    private DisbursementProcessingConfiguration(Guid id) : base(id)
    {
    }

    private DisbursementProcessingConfiguration(Guid id, IRouteEvents handler) : base(id, handler)
    {
    }

    protected override void InitializeFromCreateCommand(CreateDisbursementProcessingConfiguration command)
    {
        Raise(
            EntityCreatedEventBuilder<DisbursementProcessingConfigurationCreated>
                .For(this)
                .From(command)
                .With(dpc => dpc.DisbursementProviderId, command.DisbursementProviderId)
                .Build()
        );
    }

    public void Apply(DisbursementProcessingConfigurationCreated dpc)
    {
        _disbursementProviderId = dpc.DisbursementProviderId;
    }

    public void Handle(AddProcessingConfigurationFundingMethod afm)
    {
        var paymentMethod = DebitCardPaymentMethod.Create(afm);

        Raise(
            EntityChangedEventBuilder<DisbursementFundingPaymentMethodAdded>
                .For(this)
                .From(afm)
                .With(e => e.DisbursementFundingPaymentMethodId, paymentMethod.Id)
                .Build()
        );
    }

    public void Handle(ValidateDisbursement command)
    {
        var disbursementProvider = InstanceProvider.GetById<DisbursementProvider>(_disbursementProviderId);
        try
        {
            disbursementProvider.Handle(command);
        }
    }
}