
using FluentValidation;
using System.Text.RegularExpressions;
using Zayyen.Core.Helping;

namespace Zayyen.Application.StoreRequests.Commands.AddStoreRequest
{
    public class AddStoreRequestCommandValidator : AbstractValidator<AddStoreRequestCommand>
    {
        public AddStoreRequestCommandValidator()
        {

            RuleFor(x => x.StoreName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Description)
                .NotEmpty();

            RuleFor(x => x.Address)
                .NotEmpty();

            RuleFor(x => x.FeaturedImage)
                .NotNull();

            RuleFor(x => x.Logo)
                .NotNull();

            RuleFor(x => x.WorkingHoursStart)
                .GreaterThanOrEqualTo(TimeSpan.Zero)
                .LessThan(TimeSpan.FromHours(24));

            RuleFor(x => x.WorkingHoursEnd)
                .GreaterThan(TimeSpan.Zero)
                .LessThan(TimeSpan.FromHours(24))
                .GreaterThan(x => x.WorkingHoursStart)
                .WithMessage("انتهاء ساعات العمل يجب أن يكون أكبر من بداية ساعات العمل");

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^09[1-9][0-9]{7}$")
                .WithMessage("رقم الهاتف غير صحيح");

            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
                .MaximumLength(50).WithMessage("البريد الإلكتروني يجب ألا يتجاوز 50 حرفاً")
                .EmailAddress().WithMessage("صيغة البريد الإلكتروني غير صحيحة")
                .Matches(@"^[a-zA-Z0-9._%+-]+@gmail\.com$", RegexOptions.IgnoreCase)
                .WithMessage("يجب أن يكون البريد الإلكتروني من Gmail");

            RuleFor(x => x.NationalIdFrontImage)
                .NotNull();

            RuleFor(x => x.NationalIdBackImage)
                .NotNull();

            RuleFor(x => x.StoreLicense)
                .NotNull();
        }
    }
}
