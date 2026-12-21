using FluentValidation;
namespace Zayyen.Application.Products.Commands.Create
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
            RuleFor(x => x.Request).NotNull();
            RuleFor(x => x.Request.Name).NotEmpty().MaximumLength(100).WithMessage("اسمالمنتجلايمكنأنيكونفارغًا");
            RuleFor(x => x.Request.Description).NotEmpty().MaximumLength(500).WithMessage("الوصفلايمكنأنيكونفارغًا");
            RuleFor(x => x.Request.Image).NotNull().WithMessage("الصورةلايمكنأنتكونفارغة");
            RuleFor(x => x.Request.Price).GreaterThan(0).WithMessage("السعرلايجبانيكوناقلاويساويالصفر");
        }
    }
}
