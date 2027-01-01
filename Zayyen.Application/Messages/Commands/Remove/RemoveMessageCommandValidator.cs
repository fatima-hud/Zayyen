using FluentValidation;

namespace Zayyen.Application.Messages.Commands.Remove;

public class RemoveMessageCommandValidator : AbstractValidator<RemoveMessageCommand>
{
    public RemoveMessageCommandValidator()
    {
        RuleFor(x => x.ComplaintId).GreaterThan(0).WithMessage("معرّف الشكوى غير صالح");
        RuleFor(x => x.MessageId).GreaterThan(0).WithMessage("معرّف الرسالة غير صالح");
    }
}
