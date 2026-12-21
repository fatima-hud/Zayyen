using Zayyen.Application.Dto.Authontication.Request;

namespace Zayyen.Application.Services.Emails
 {
    public interface IEmailService
     {
        Task <bool > SendEmailAsync(string email, string subject, string htmlMessage);
    
        Task<Result> ConfirmEmailAsync(ConfirmEmailRequest request,CancellationToken cancellationToken=default);
        Task<string?> CreateOtp(string Email);
        Task<Result> ResendOtpCodeAsync(ResendOtpRequest request,CancellationToken cancellationToken=default);
    }
}
