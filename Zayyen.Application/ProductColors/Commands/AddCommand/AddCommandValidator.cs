using FluentValidation;
using Org.BouncyCastle.Asn1.Ocsp;
using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Dto.Response;

namespace Zayyen.Application.ProductColors.Commands.AddCommand
{
    public class AddCommandValidator : AbstractValidator<AddCommand>
    {
        public AddCommandValidator()
        {
            RuleFor(x => x.productId).NotEmpty().WithMessage("معرف المنتج مطلوب");
            RuleFor(x => x.Color).NotEmpty().WithMessage("اللون مطلوب");
            RuleFor(x => x.ColorHexCode).NotEmpty().WithMessage("رمز اللون مطلوب");
            RuleFor(x => x.Image).NotNull().WithMessage("الصورة مطلوبة");
        }
    }
}
