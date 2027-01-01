namespace Zayyen.Application.Dto.Response
{
    public class RefreshTokenResult
    {
        public string UserName { get; set; } = string.Empty;

        public string RefreshTokenString { get; set; } = string.Empty;

        public DateTime ExpireIn { get; set; }
    }
}