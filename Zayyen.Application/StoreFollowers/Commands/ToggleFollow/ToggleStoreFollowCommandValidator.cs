using FluentValidation;

namespace Zayyen.Application.StoreFollowers.Commands.ToggleFollow;

public class ToggleStoreFollowCommandValidator : AbstractValidator<ToggleStoreFollowCommand>
{
    public ToggleStoreFollowCommandValidator()
    {
        RuleFor(x => x.StoreId).GreaterThan(0).WithMessage("معرّف المتجر غير صالح");
    }
}
