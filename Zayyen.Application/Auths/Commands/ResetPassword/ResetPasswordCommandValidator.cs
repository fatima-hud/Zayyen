using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Zayyen.Application.Auths.Commands.ResetPassword
{
    public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
    .Cascade(CascadeMode.Stop)
    .NotEmpty()
    .WithMessage("البريد الإلكتروني مطلوب")
    .MaximumLength(50)
    .EmailAddress()
    .Must(email =>
        Regex.IsMatch(
            email,
            @"^[a-zA-Z0-9._%+-]+@gmail\.com$",
            RegexOptions.IgnoreCase))
    .WithMessage("يجب أن يكون البريد الإلكتروني من Gmail");

               RuleFor(x => x.Code)
       .Cascade(CascadeMode.Stop)
       .NotEmpty()
       .WithMessage("كود التأكيد مطلوب")
       .Matches(@"^\d{6}$")
       .WithMessage("الكود يجب أن يتكون من 6 أرقام");
            RuleFor(x => x.NewPassword)
     .NotEmpty()
     .MinimumLength(8)
     .MaximumLength(128).WithMessage("كلمة المرور لازم تكون 8 محارف على الأقل");
        }

    }
}
