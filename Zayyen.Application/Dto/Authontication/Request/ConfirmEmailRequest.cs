using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Authontication.Request
{
    public class ConfirmEmailRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required]
        public string Code { get; set; } = string.Empty;
    }
}
