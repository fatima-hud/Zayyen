
namespace Zayyen.Core.Entity.Identity
{
    public class UserRefreshToken
    {
        public int Id { get; set; }

        // Hashed Refresh Token
        public string RefreshToken { get; set; } = null!;

        public DateTime ExpiresOn { get; set; }

        public DateTime CreatesOn { get; set; }

        public DateTime? RevokeOn { get; set; }

        public string UserId { get; set; } = null!;

        public User User { get; set; } = null!;

        public bool IsRevoked { get; private set; }

        public bool IsExpired => DateTime.UtcNow >= ExpiresOn;

        public bool IsActive => !IsRevoked && !IsExpired;

        public void Revoke()
        {
            IsRevoked = true;
            RevokeOn = DateTime.UtcNow;
        }
    }
}
