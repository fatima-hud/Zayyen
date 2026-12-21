namespace Zayyen.Application.Dto.Authontication.Response
{
    public class AuthResponse
    {

        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresIn { get; set; }

    }
}
