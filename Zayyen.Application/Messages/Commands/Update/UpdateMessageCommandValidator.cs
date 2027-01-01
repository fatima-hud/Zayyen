using FluentValidation;

namespace Zayyen.Application.Messages.Commands.Update;

public class UpdateMessageCommandValidator : AbstractValidator<UpdateMessageCommand>
{
    public UpdateMessageCommandValidator()
    {
        RuleFor(x => x.ComplaintId).GreaterThan(0).WithMessage("معرّف الشكوى غير صالح");
        RuleFor(x => x.MessageId).GreaterThan(0).WithMessage("معرّف الرسالة غير صالح");
        RuleFor(x => x.MessageText).NotEmpty().WithMessage("نص الرسالة مطلوب");
    }
}
