using System.Text.Json.Serialization;

namespace Zayyen.Application.Dto.Authontication.Response
{
    public class AuthModel
    {

        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<string> Role { get; set; } = new List<string>();
        public string Token { get; set; } = string.Empty;

        [JsonIgnore]
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiration { get; set; }

    }
}
