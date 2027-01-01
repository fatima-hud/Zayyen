using FluentValidation;

namespace Zayyen.Application.Complaints.Commands.Add;

public class AddComplaintCommandValidator : AbstractValidator<AddComplaintCommand>
{
    public AddComplaintCommandValidator()
    {
        RuleFor(x => x.StoreId).GreaterThan(0).WithMessage("معرّف المتجر غير صالح");
        RuleFor(x => x.Title).NotEmpty().WithMessage("عنوان الشكوى مطلوب");
    }
}
