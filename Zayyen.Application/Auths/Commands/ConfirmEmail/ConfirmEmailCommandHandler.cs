using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Auths.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandHandler:IRequestHandler<ConfirmEmailCommand,Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;

        public ConfirmEmailCommandHandler(IUserRepository userRepository, UserManager<User> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetActiveUserByEmailAsync(request.Email, cancellationToken);

            if (user == null || user.IsDeleted)
                return Result.NotFound("مستخدم غير موجود");

            if (user.EmailConfirmed)
                return Result.BadRequest("الإيميل مؤكد");

            if (user.ResetPasswordCode != request.Code ||
                user.ResetPasswordCodeExpiry < DateTime.UtcNow)
            {
                return Result.BadRequest("فشلت عملية تأكيد الإيميل");
            }

            user.EmailConfirmed = true;

            await _userManager.UpdateAsync(user);

            return Result.Success();
        }
    }
    
}
