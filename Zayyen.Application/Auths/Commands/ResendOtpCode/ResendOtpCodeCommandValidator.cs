using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Auths.Commands.ResendOtpCode
{
    public class ResendOtpCodeCommandValidator : AbstractValidator<ResendOtpCodeCommand>
    {
        public ResendOtpCodeCommandValidator()
        {
            RuleFor(x => x.Email)
             .Cascade(CascadeMode.Stop)
             .NotEmpty()
             .WithMessage("البريد الإلكتروني مطلوب")
             .EmailAddress()
             .WithMessage("صيغة البريد الإلكتروني غير صحيحة");
        }
    }
}
