using Eventually.Domain;
using Eventually.Domain.EventBuilders;
using NEventStore.Domain;

namespace InstantFunding;

public class Disbursement : AggregateBase<Disbursement, ProcessDisbursement, IDisbursementEvent>
{
    private Disbursement(Guid id) : base(id)
    {
    }

    private Disbursement(Guid id, IRouteEvents handler) : base(id, handler)
    {
    }

    protected override void InitializeFromCreateCommand(ProcessDisbursement command)
    {
        Raise(
            EntityCreatedEventBuilder<DisbursementRequested>
                .For(this)
                .From(command)
                .With(e => e.DisbursementProcessingConfigurationId, command.DisbursementProcessingConfigurationId)
                .With(e => e.Amount, command.Amount)
                .With(e => e.CardNumber, command.CardNumber)
                .With(e => e.ExpirationDate, command.ExpirationDate)
                .Build()
        );

        var configuration = InstanceProvider.GetById<DisbursementProcessingConfiguration>(command.DisbursementProcessingConfigurationId);
        try
        {
            configuration.Handle(ValidateDisbursement.From(command, Id));
        }
        catch (Exception ex)
        {
            Raise(
                EntityChangedEventBuilder<DisbursementFailed>
                    .For(this)
                    .From(command)
                    .With(e => e.Reason, ex.Message)
                    .Build()
            );
            throw;
        }


    }
}