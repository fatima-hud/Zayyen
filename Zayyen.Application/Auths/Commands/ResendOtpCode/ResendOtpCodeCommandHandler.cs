using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Services.Emails;

namespace Zayyen.Application.Auths.Commands.ResendOtpCode
{
    public class ResendOtpCodeCommandHandler : IRequestHandler<ResendOtpCodeCommand, Result>
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;

        public ResendOtpCodeCommandHandler(UserManager<User> userManager, IEmailService emailService, IUserRepository userRepository)
        {
            _userManager = userManager;
            _emailService = emailService;
            _userRepository = userRepository;
        }

        public async Task<Result> Handle(ResendOtpCodeCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);


            if (user == null)
                return Result.BadRequest("إدخال خاطئ");

            var code = await _emailService.CreateOtp(request.Email,cancellationToken);

            if (code == null)
                return Result.BadRequest("فشل في إرسال تأكيد الإيميل");

            await using var trans = await _userRepository.BeginTransactionAsync();
            try
            {
                if (!await _userRepository.AddCodeAsync(
                    user.Id, code))
                {
                    await trans.RollbackAsync();

                    return Result.BadRequest("");
                }
                     
                await trans.CommitAsync();

                return Result.Success();
            }
            catch
            {
                await trans.RollbackAsync();
                throw;
            }
        }
           
    }
}
