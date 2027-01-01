using FluentValidation;

namespace Zayyen.Application.ProductImages.Commands.SetMain;

public class SetMainProductImageCommandValidator : AbstractValidator<SetMainProductImageCommand>
{
    public SetMainProductImageCommandValidator()
    {
        RuleFor(x => x.ImageId).GreaterThan(0).WithMessage("معرّف الصورة غير صالح");
    }
}
