using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Dto.LogIn.Response;
using Zayyen.Core.Results;

namespace Zayyen.Application.Auths.Commands.Login
{
    public class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator()
        {
            RuleFor(x => x.Email)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("البريد الإلكتروني مطلوب")
                .EmailAddress()
                .WithMessage("صيغة البريد الإلكتروني غير صحيحة")
                .MaximumLength(50);

            RuleFor(x => x.Password)
      .Cascade(CascadeMode.Stop)
      .NotEmpty()
      .WithMessage("كلمة المرور مطلوبة")
      .MaximumLength(128);
        }

       
    }
}
