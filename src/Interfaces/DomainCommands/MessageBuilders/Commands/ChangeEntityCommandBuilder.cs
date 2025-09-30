using System;

namespace Eventually.Interfaces.DomainCommands.MessageBuilders.Commands
{
    public class ChangeEntityCommandBuilder<TCommand> :
        DomainCommandBuilder<TCommand, IChangeEntityCommandBuilder<TCommand>>,
        IChangeEntityCommandBuilder<TCommand>
        where TCommand : ChangeEntityCommand
    {
        public static ChangeEntityCommandBuilder<TCommand> From(CreateEntityCommand command, Guid entityId)
        {
            var builder = new ChangeEntityCommandBuilder<TCommand>();
            return (ChangeEntityCommandBuilder<TCommand>)builder!
                .With(cmd => cmd.EntityId, entityId)
                .With(cmd => cmd.IssuingUserId, command.IssuingUserId)
                .With(cmd => cmd.CorrelationId, command.CorrelationId);
        }

        public static ChangeEntityCommandBuilder<TCommand> From(ChangeEntityCommand command)
        {
            var builder = (ChangeEntityCommandBuilder<TCommand>) Activator.CreateInstance(typeof(ChangeEntityCommandBuilder<TCommand>), true);
            return (ChangeEntityCommandBuilder<TCommand>)builder!
                .With(cmd => cmd.EntityId, command.EntityId)
                .With(cmd => cmd.IssuingUserId, command.IssuingUserId)
                .With(cmd => cmd.CorrelationId, command.CorrelationId);
        }

        private ChangeEntityCommandBuilder() { }
    }

    public static class ChangeEntityCommandBuilder
    {
        public static ChangeEntityCommandBuilder<TCommand> For<TCommand>(Guid entityId) where TCommand : ChangeEntityCommand
        {
            var builder = (ChangeEntityCommandBuilder<TCommand>) Activator.CreateInstance(typeof(ChangeEntityCommandBuilder<TCommand>), true);
            return (ChangeEntityCommandBuilder<TCommand>) builder!
                .With(cmd => cmd.EntityId, entityId);
        }
    }

}