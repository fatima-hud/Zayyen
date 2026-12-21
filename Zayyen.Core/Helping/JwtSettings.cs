namespace Zayyen.Core.Helping
{
    public class JwtSettings
    {
        public string SecretKey { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public bool validateIssuer { get; set; }
        public bool validateAudience { get; set; }
        public bool validateLifetime { get; set; }
        public bool validateIssuerSigningKey { get; set; }
        public int AccessTokenExpireMinute { get; set; }
        public int RefreshTokenExpireDay { get; set; }
    }
}
