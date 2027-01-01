using FluentValidation;
using System.Text.RegularExpressions;

namespace Zayyen.Application.Stores.Commands.UpdateStore
{
    public class UpdateStoreCommandValidator : AbstractValidator<UpdateStoreCommand>
    {
        public UpdateStoreCommandValidator()
        {
       
         
                RuleFor(x => x.StoreName)
                    .MaximumLength(100)
                    .WithMessage("اسم المتجر يجب ألا يتجاوز 100 حرف");

                RuleFor(x => x.Description)
                    .MaximumLength(1000)
                    .WithMessage("الوصف طويل جداً");

                RuleFor(x => x.Address)
                    .MaximumLength(250)
                    .WithMessage("العنوان طويل جداً");

                RuleFor(x => x.PhoneNumber)
                    .Cascade(CascadeMode.Stop)
                    .Matches(@"^09[1-9][0-9]{7}$")
                    .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber))
                    .WithMessage("رقم الهاتف غير صحيح");

                RuleFor(x => x.WorkingHoursStart)
                    .Must(time => !time.HasValue ||
                                  (time.Value >= TimeSpan.Zero &&
                                   time.Value < TimeSpan.FromHours(24)))
                    .WithMessage("وقت بداية العمل غير صحيح");

                RuleFor(x => x.WorkingHoursEnd)
                    .Must(time => !time.HasValue ||
                                  (time.Value > TimeSpan.Zero &&
                                   time.Value < TimeSpan.FromHours(24)))
                    .WithMessage("وقت انتهاء العمل غير صحيح");

                RuleFor(x => x)
                    .Must(data =>
                        !data.WorkingHoursStart.HasValue ||
                        !data.WorkingHoursEnd.HasValue ||
                        data.WorkingHoursEnd > data.WorkingHoursStart)
                    .WithMessage("انتهاء ساعات العمل يجب أن يكون أكبر من بداية ساعات العمل");
           
        }
    }
}