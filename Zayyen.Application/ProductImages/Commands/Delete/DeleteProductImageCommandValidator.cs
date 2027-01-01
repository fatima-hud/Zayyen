using FluentValidation;

namespace Zayyen.Application.ProductImages.Commands.Delete;

public class DeleteProductImageCommandValidator : AbstractValidator<DeleteProductImageCommand>
{
    public DeleteProductImageCommandValidator()
    {
        RuleFor(x => x.ImageId).GreaterThan(0).WithMessage("معرّف الصورة غير صالح");
    }
}
