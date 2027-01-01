using FluentValidation;

namespace Zayyen.Application.Messages.Commands.MarkAsRead;

public class MarkMessagesAsReadCommandValidator : AbstractValidator<MarkMessagesAsReadCommand>
{
    public MarkMessagesAsReadCommandValidator()
    {
        RuleFor(x => x.ComplaintId).GreaterThan(0).WithMessage("معرّف الشكوى غير صالح");
    }
}
