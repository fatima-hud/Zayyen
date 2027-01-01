using FluentValidation;

namespace Zayyen.Application.ProductImages.Commands.Add;

public class AddProductImageCommandValidator : AbstractValidator<AddProductImageCommand>
{
    public AddProductImageCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("معرّف المنتج غير صالح");
        RuleFor(x => x.Color).NotEmpty().WithMessage("اللون مطلوب");
        RuleFor(x => x.Image).NotNull().WithMessage("الصورة مطلوبة");
    }
}
