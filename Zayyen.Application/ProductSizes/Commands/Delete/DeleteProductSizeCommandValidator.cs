using FluentValidation;

namespace Zayyen.Application.ProductSizes.Commands.Delete;

public class DeleteProductSizeCommandValidator : AbstractValidator<DeleteProductSizeCommand>
{
    public DeleteProductSizeCommandValidator()
    {
        RuleFor(x => x.ProductVariantId).GreaterThan(0).WithMessage("معرّف المتغير غير صالح");
    }
}
