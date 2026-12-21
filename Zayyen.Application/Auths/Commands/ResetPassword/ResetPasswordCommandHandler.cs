using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Auths.Commands.ResetPassword
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;

        public ResetPasswordCommandHandler(IUserRepository userRepository, UserManager<User> userManager)
        {
            _userRepository = userRepository;
            _userManager = userManager;
        }

        public async Task<Result> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            using var trans = await _userRepository.BeginTransactionAsync();
            try
            {
                var user = await _userRepository.GetActiveUserByEmailAsync(request.Email, cancellationToken);
                if (user == null)
                    return Result.NotFound("المستخدم غير موجود");
                if (user.ResetPasswordCode != request.Code ||
                    user.ResetPasswordCodeExpiry < DateTime.UtcNow)
                {
                    await trans.RollbackAsync();
                    return Result.Failure("انتهاء مدة صلاحية الكود");
                }
                var RemovePasswordResult = await _userManager.RemovePasswordAsync(user);
                if (!RemovePasswordResult.Succeeded)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest(string.Join(", ", RemovePasswordResult.Errors.Select(e => e.Description)));
                }
                if (await _userManager.HasPasswordAsync(user))
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest("فشل في تغيير كلمة المرور");
                }
                var AddNewPasswordresult = await _userManager.AddPasswordAsync(user, request.NewPassword);
                if (!AddNewPasswordresult.Succeeded)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest(string.Join(", ", AddNewPasswordresult.Errors.Select(e => e.Description)));
                }

                await trans.CommitAsync();
                return Result.Success();
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result.Failure("خطا داخلي", failureType: ResultFailureType.InternalError);
            }
        }
    }
}