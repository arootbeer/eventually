using Eventually.Interfaces.DomainEvents;

namespace Eventually.Portal.Domain.IAAA.Events.Users
{
    public class UserCreated : DomainEntityCreatedEventBase, IUserEvent
    {
        public string Username { get; init; }
        
        public string LoginHash { get; init; }

        public byte[] SaltedPasswordHash { get; init; }

        public byte[] PasswordSalt { get; init; }
    }
}