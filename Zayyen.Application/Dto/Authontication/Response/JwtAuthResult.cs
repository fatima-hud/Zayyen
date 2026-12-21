using Zayyen.Application.Dto.Response;

namespace Zayyen.Application.Dto.Authontication.Response
{
    public class JwtAuthResult
    {
        public string AccessToken { get; set; } = string.Empty;
        public RefreshTokenResult RefreshToken { get; set; } = new RefreshTokenResult();
    }
}
