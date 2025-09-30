using Eventually.Domain;
using Eventually.Domain.EventBuilders;
using Eventually.Interfaces.DomainCommands.MessageBuilders.Commands;
using NEventStore.Domain;
using NodaTime;

namespace InstantFunding;

public class DisbursementProvider : AggregateBase<DisbursementProvider, CreateDisbursementProvider, IDisbursementProviderEvent>
{
    private string _repayOrgId;
    private string _integratorId;
    private string _name;
    private readonly Dictionary<Guid, DisbursementProcessingConfiguration> _processingConfigurations = new();
    private decimal? _dailyVelocityLimit;
    private Instant _currentDisbursementVelocityPeriodStartTime;
    private decimal _currentDisbursementVelocityAmount;

    private DisbursementProvider(Guid id) : base(id)
    {
    }

    private DisbursementProvider(Guid id, IRouteEvents handler) : base(id, handler)
    {
    }

    protected override void InitializeFromCreateCommand(CreateDisbursementProvider command)
    {
        Raise(
            EntityCreatedEventBuilder<DisbursementProviderCreated>
                .For(this)
                .From(command)
                .With(dpc => dpc.RepayOrgId, command.RepayOrgId)
                .With(dpc => dpc.IntegratorId, command.IntegratorId)
                .Build()
        );

        Raise(
            EntityChangedEventBuilder<DisbursementProviderNameChanged>
                .For(this)
                .From(command)
                .With(e => e.Name, command.Name)
                .Build()
        );

        Raise(
            EntityChangedEventBuilder<DisbursementProviderDailyVelocityLimitChanged>
                .For(this)
                .From(command)
                .With(e => e.DailyVelocityLimit, command.DailyVelocityLimit)
                .Build()
        );
    }

    public void Apply(DisbursementProviderCreated dpc)
    {
        _repayOrgId = dpc.RepayOrgId;
        _integratorId = dpc.IntegratorId;
    }

    public void Apply(DisbursementProviderNameChanged dpnc)
    {
        _name = dpnc.Name;
    }

    public void Apply(DisbursementProviderDailyVelocityLimitChanged dpdvlc)
    {
        _dailyVelocityLimit = dpdvlc.DailyVelocityLimit;
    }

    public void Handle(AddDisbursementProcessingConfiguration command)
    {
        var config = DisbursementProcessingConfiguration.Create(command);

        Raise(
            EntityChangedEventBuilder<DisbursementProcessingConfigurationAdded>
                .For(this)
                .From(command)
                .With(e => e.DisbursementProcessingConfigurationId, config.Id)
                .Build()
        );
    }

    public void Apply(DisbursementProcessingConfigurationAdded dpca)
    {
        _processingConfigurations.Add(
            dpca.DisbursementProcessingConfigurationId,
            InstanceProvider.GetById<DisbursementProcessingConfiguration>(dpca.DisbursementProcessingConfigurationId)
        );
    }

    public void Handle(ValidateDisbursement command)
    {
        var validateNotDuplicateTransaction = ChangeEntityCommandBuilder<ValidateDisbursementIsNotDuplicateTransaction>
            .From(command)
            .With(c => c.Amount, command.Amount)
            .With(c => c.CardNumber, command.CardNumber)
            .With(c => c.ExpirationDate, command.ExpirationDate)
            .Build();
        Handle(validateNotDuplicateTransaction);

        var ensureVelocityDate = ChangeEntityCommandBuilder<EnsureDisbursementProviderVelocityDate>.From(command).Build();
        Handle(ensureVelocityDate);

        var validateDisbursementVelocity = ChangeEntityCommandBuilder<ValidateDisbursementVelocity>.From(command)
            .With(c => c.Amount, command.Amount)
            .Build();
        Handle(validateDisbursementVelocity);


    }

    private void Handle(ValidateDisbursementIsNotDuplicateTransaction validateNotDuplicateTransaction)
    {
        throw new NotImplementedException();
    }

    private void Handle(ValidateDisbursementVelocity command)
    {
        if (_dailyVelocityLimit is > 0 && _currentDisbursementVelocityAmount + command.Amount > _dailyVelocityLimit)
        {
            Raise(
                EntityChangedEventBuilder<DisbursementVelocityCheckFailed>
                    .For(this)
                    .From(command)
                    .With(e => e.DisbursementId, command.EntityId)
                    .With(e => e.DailyVelocityLimit, _dailyVelocityLimit.Value)
                    .With(e => e.CurrentVelocityAmount, _currentDisbursementVelocityAmount)
                    .With(e => e.AttemptedDisbursementAmount, command.Amount)
                    .Build()
            );


        }
    }

    private void Handle(EnsureDisbursementProviderVelocityDate ensureVelocityDate)
    {
        var now = SystemClock.Instance.GetCurrentInstant();
        if (_currentDisbursementVelocityPeriodStartTime < now - Duration.FromHours(24))
        {
            Raise(
                EntityChangedEventBuilder<DisbursementVelocityPeriodReset>
                    .For(this)
                    .From(ensureVelocityDate)
                    .With(e => e.NewVelocityPeriodStartTime, GetVelocityPeriodStartTime())
                    .Build()
                );
        }
    }

    public void Apply(DisbursementVelocityPeriodReset dvpr)
    {
        _currentDisbursementVelocityPeriodStartTime = dvpr.NewVelocityPeriodStartTime;
        _currentDisbursementVelocityAmount = 0;
    }

    private Instant GetVelocityPeriodStartTime()
    {
        // TODO: real implementation
        return SystemClock.Instance.GetCurrentInstant();
    }
}