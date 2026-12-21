using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Services.Emails;
using Zayyen.Application.Services.Users;

namespace Zayyen.Application.Auths.Commands.ForgotPassword
{
    public class ForgetPasswordCommandHandler : IRequestHandler<ForgetPasswordCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly IEmailService _emailService;

        public ForgetPasswordCommandHandler(IUserRepository userRepository, IEmailService emailService)
        {
            _userRepository = userRepository;
            _emailService = emailService;
        }

        public async Task<Result> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetActiveUserByEmailAsync(request.Email, cancellationToken);
            if (user == null)
                return Result.NotFound("المستخدم غير موجود");
            //Generate Random Number
            var code = await _emailService.CreateOtp(request.Email);
            if (code is null)
            {
                return Result.BadRequest("فشل ارسال الكود لتأكيد البريد الالكتروني");
            }
            if (!await _userRepository.AddCodeAsync(user.Id, code, cancellationToken))
            {
                return Result.BadRequest("حدث خطا داخلي");
            }
            return Result.Success();

        }

    }
}
