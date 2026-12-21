using Microsoft.Extensions.Logging;
using Zayyen.Application.Services.OtpCodes;

namespace Zayyen.Application.Auths.Commands.Add
{
    public class AddUserCommandHandler : IRequestHandler<AddUserCommand, Result>
    {
        private readonly UserManager<User> _userManager;
        private readonly IUserRepository _userRepository;
        private readonly IOtpCodeService _otpCodeService;
        


        public AddUserCommandHandler(UserManager<User> userManager, IUserRepository userRepository, IOtpCodeService otpCodeService)
        {
            _userManager = userManager;
            _userRepository = userRepository;
            _otpCodeService = otpCodeService;
        

        }

        public async Task<Result> Handle(AddUserCommand request, CancellationToken cancellationToken)
        {
          
            var user = new User
            {

                UserName = request.UserName,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                PhoneNumber = request.PhoneNumber,
                BirthDate = request.BirthDate,
                Gender = request.Gender
            };

            var existUserName = await _userRepository.GetActiveUserByUserNameAsync(request.UserName, cancellationToken);

            if (existUserName != null)
            {
                return Result.BadRequest("اسم الستخدم موجود مسبقا");
            }
            var existUser = await _userRepository.GetActiveUserByEmailAsync(request.Email, cancellationToken);
            if (existUser != null)
            {
                return Result.BadRequest("البريد الإلكتروني موجود مسبقا");
            }

            var exitPhoneNumber = await _userRepository.PhoneNumberHasFoundAsync(request.PhoneNumber, cancellationToken);
            if (exitPhoneNumber)
            {
                return Result.BadRequest("رقم الهاتف موجود مسبقا");
            }
            var trans = await _userRepository.BeginTransactionAsync();
            try
            {

                var createResult = await _userManager.CreateAsync(user, request.Password);
                if (!createResult.Succeeded)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest(string.Join(",",
                    createResult.Errors.Select(x => x.Description).ToList()));
                }

                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    await trans.RollbackAsync(cancellationToken);

                    return Result.BadRequest(
                        string.Join(", ",
                            roleResult.Errors.Select(x => x.Description)));
                }

                var code = await _otpCodeService.CreateOtp(user.Email);
                if (code is null)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result.BadRequest("فشل ارسال الكود لتأكيد البريد الالكتروني");

                }
                if (!await _userRepository.AddCodeAsync(user.Id, code, cancellationToken))
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result.BadRequest("حدث خطأ داخلي");
                }
                await trans.CommitAsync(cancellationToken);
                return Result.Success();
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);

                return Result.Failure($"حدث خطأ داخلي: ", failureType: ResultFailureType.InternalError);
            }
        }
    }
}
