using Eventually.Interfaces.DomainEvents;

namespace Eventually.Portal.Domain.IAAA.Events.Users
{
    public class UserLoginTokenSet : DomainEntityChangedEventBase, IUserEvent
    {
        public string LoginProvider { get; init; }
        
        public string TokenName { get; init; }

        public string TokenValue { get; init; }
    }
}