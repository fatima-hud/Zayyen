using System.ComponentModel.DataAnnotations;


namespace Zayyen.Application.Services.Emails
 {
    public interface IEmailService
     {
        Task <bool > SendEmailAsync(string email, string subject, string htmlMessage,CancellationToken cancellationToken);
    
        Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request,CancellationToken cancellationToken=default);
        Task<string?> CreateOtp(string Email,CancellationToken cancellationToken);
        Task<Result> ResendOtpCodeAsync(ResendOtpRequest request,CancellationToken cancellationToken=default);
    }
    public class ConfirmEmailRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        public string Code { get; set; } = null!;
    }
    public class ResendOtpRequest
    {
        [Required, EmailAddress]
        public string Email { get; set; } = null!;
    }
}
