using FluentValidation;

namespace Zayyen.Application.Auths.Commands.ConfirmEmail
{
    public class ConfirmEmailCommandValidator : AbstractValidator<ConfirmEmailCommand>
    {
        public ConfirmEmailCommandValidator()
        {
         
            RuleFor(x => x.Code)
       .Cascade(CascadeMode.Stop)
       .NotEmpty()
       .WithMessage("كود التأكيد مطلوب")
       .Matches(@"^\d{6}$")
       .WithMessage("الكود يجب أن يتكون من 6 أرقام");

            RuleFor(x => x.Email)
             .Cascade(CascadeMode.Stop)
             .NotEmpty()
             .WithMessage("البريد الإلكتروني مطلوب")
             .EmailAddress()
             .WithMessage("صيغة البريد الإلكتروني غير صحيحة");


        }
    }
}
