using Zayyen.Application.Dto.Authontication.Request;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.OtpCodes
 {
    public interface IOtpCodeService
     {
        Task <Result > ConfirmEmailAsync(ConfirmEmailRequest request,CancellationToken cancellationToken=default);
        Task <string ? > CreateOtp(string Email);
        Task <Result > ResendOtpCodeAsync(ResendOtpRequest request);
        Task <bool > CheckFormEmailAsync(string email);
    }
}
