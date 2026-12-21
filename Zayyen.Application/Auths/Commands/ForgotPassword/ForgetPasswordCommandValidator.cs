using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Zayyen.Application.Auths.Commands.ForgotPassword
{
    public class ForgetPasswordCommandValidator : AbstractValidator<ForgetPasswordCommand>
    {
        public ForgetPasswordCommandValidator()
        {
            RuleFor(x => x.Email)
              .Cascade(CascadeMode.Stop)
              .NotEmpty()
              .WithMessage("البريد الإلكتروني مطلوب")
              .MaximumLength(50)
              .WithMessage("البريد الإلكتروني طويل جداً")
              .EmailAddress()
              .WithMessage("صيغة البريد الإلكتروني غير صحيحة")
              .Must(email => Regex.IsMatch(
                  email,
                  @"^[a-zA-Z0-9._%+-]+@gmail\.com$",
                  RegexOptions.IgnoreCase))
              .WithMessage("يجب أن يكون البريد الإلكتروني من Gmail");
        }
    }
}
