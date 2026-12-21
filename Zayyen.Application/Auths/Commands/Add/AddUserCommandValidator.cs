using FluentValidation;
using System.Text.RegularExpressions;
using Zayyen.Core.Helping;

namespace Zayyen.Application.Auths.Commands.Add
{
    public class AddUserCommandValidator : AbstractValidator<AddUserCommand>
    {
        public AddUserCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50).WithMessage("الاسم الاول مطلوب");
            RuleFor(x => x.LastName).NotEmpty().MaximumLength(50).WithMessage("الاسم الاخير مطلوب");

            RuleFor(x => x.UserName).NotEmpty().MaximumLength(20);
            RuleFor(x => x.PhoneNumber)
      .Cascade(CascadeMode.Stop)
      .NotEmpty()
      .Matches(@"^09[1-9]\d{7}$")
      .WithMessage("رقم الهاتف غير صحيح");


            RuleFor(x => x.Password)
     .NotEmpty()
     .MinimumLength(8)
     .MaximumLength(128).WithMessage("كلمة المرور لازم تكون 8 محارف على الأقل");
            RuleFor(x => x.BirthDate)
               .Must(date =>
                   date >= BirthDateSettings.minDate &&
                   date <= BirthDateSettings.maxDate)
               .WithMessage("تاريخ الميلاد غير صحيح");

            RuleFor(x => x.Gender)
                .IsInEnum()
                .WithMessage("جنس المستخدم يجب أن يكون 0 للذكر و1 للأنثى");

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

        }
    }
}
