using System.Text.RegularExpressions;
using Zayyen.Core.Helping;
using Zayyen.Application.Dto.User;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Users.Commands.UpdateProfile;

public class UpdateProfileCommandHandler : IRequestHandler<UpdateProfileCommand, Result<ResponseUserDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProfileCommandHandler(
        UserManager<User> userManager,
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseUserDto>> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseUserDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseUserDto>.NotFound("المستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseUserDto>.BadRequest("User is banned");
        }
        if (!string.IsNullOrEmpty(request.FirstName))
        {
            user.FirstName = request.FirstName;
        }
        if (!string.IsNullOrEmpty(request.LastName))
        {
            user.LastName = request.LastName;
        }
        if (!string.IsNullOrEmpty(request.PhoneNumber))
        {
            var exitPhoneNumber = await _userRepository.PhoneNumberHasFoundAsync(request.PhoneNumber, cancellationToken);
            if (exitPhoneNumber)
            {
                return Result<ResponseUserDto>.BadRequest("رقم الهاتف موجود مسبقا");
            }
            if (!IsValidPhoneNumber(request.PhoneNumber))
            {
                return Result<ResponseUserDto>.BadRequest("رقم الهاتف غير صحيح");
            }
            user.PhoneNumber = request.PhoneNumber;
        }
        if (request.BirthDate.HasValue)
        {
            if (request.BirthDate < BirthDateSettings.minDate || request.BirthDate > BirthDateSettings.maxDate)
            {
                return Result<ResponseUserDto>.BadRequest("تاريخ الميلاد غير صحيح");
            }
            user.BirthDate = request.BirthDate.Value;
        }
        if (request.Gender.HasValue)
        {
            if (!Enum.IsDefined(typeof(enGender), request.Gender))
            {
                return Result<ResponseUserDto>.BadRequest("جنس المستخدم يجب ان يكون 0 للذكر و1 للانثى");
            }
            user.Gender = request.Gender.Value;
        }
        await _userRepository.SaveChangesAsync();
        var ret = new ResponseUserDto
        {
            Id = user.Id,
            Gender = user.Gender,
            BirthDate = user.BirthDate,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            ProfilePhoto = user.ProfilePhoto,
            UserName = user.UserName
        };
        return Result<ResponseUserDto>.Success(ret);

    }

    private static bool IsValidPhoneNumber(string phoneNumber)
        => Regex.IsMatch(phoneNumber, @"^09[1-9]{1}[0-9]{7}$");
}
