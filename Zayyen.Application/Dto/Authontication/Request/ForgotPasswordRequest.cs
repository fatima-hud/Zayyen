using System.ComponentModel.DataAnnotations;
namespace Zayyen.Application.Dto.Authontication.Request
{
    public class ForgotPasswordRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

    }
}
