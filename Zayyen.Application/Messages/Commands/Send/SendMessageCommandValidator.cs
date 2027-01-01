using FluentValidation;

namespace Zayyen.Application.Messages.Commands.Send;

public class SendMessageCommandValidator : AbstractValidator<SendMessageCommand>
{
    public SendMessageCommandValidator()
    {
        RuleFor(x => x.ComplaintId).GreaterThan(0).WithMessage("معرّف الشكوى غير صالح");
        RuleFor(x => x.MessageText).NotEmpty().WithMessage("نص الرسالة مطلوب");
    }
}
