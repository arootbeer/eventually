using Eventually.Interfaces.DomainEvents;
using NodaTime;

namespace Eventually.Portal.Domain.IAAA.Events.Users
{
    public class UserLoginAttempted : DomainEntityChangedEventBase, IUserEvent 
    {
       public string Result { get; init; }
        
        public string IPAddress { get; init; }
        
        public Instant LockoutEnd { get; init; }

        public sealed class LoginAttemptResult
        {
            public const string Succeeded = nameof(Succeeded);
            public const string Failed = nameof(Failed);
            public const string Lockout = nameof(Lockout);
        }
    }
}