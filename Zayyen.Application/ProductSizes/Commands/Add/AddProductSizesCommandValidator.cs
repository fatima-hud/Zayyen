using FluentValidation;

namespace Zayyen.Application.ProductSizes.Commands.Add;

public class AddProductSizesCommandValidator : AbstractValidator<AddProductSizesCommand>
{
    public AddProductSizesCommandValidator()
    {
        RuleFor(x => x.ProductImageId).GreaterThan(0).WithMessage("معرّف اللون غير صالح");
        RuleFor(x => x.Sizes).NotEmpty().WithMessage("يجب ادخال القياسات");
    }
}
