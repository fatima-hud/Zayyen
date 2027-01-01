using FluentValidation;

namespace Zayyen.Application.Users.Commands.UpdateProfilePhoto;

public class UpdateProfilePhotoCommandValidator : AbstractValidator<UpdateProfilePhotoCommand>
{
    public UpdateProfilePhotoCommandValidator()
    {
        RuleFor(x => x.Image).NotNull().WithMessage("لم يتم تحميل الملف");
    }
}
