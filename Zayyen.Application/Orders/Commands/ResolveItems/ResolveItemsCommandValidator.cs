using FluentValidation;

namespace Zayyen.Application.Orders.Commands.ResolveItems;

public class ResolveItemsCommandValidator : AbstractValidator<ResolveItemsCommand>
{
    public ResolveItemsCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
        RuleFor(x => x.Items).NotEmpty().WithMessage("لازم تحدد حالة كل العناصر مرة وحدة");
    }
}
