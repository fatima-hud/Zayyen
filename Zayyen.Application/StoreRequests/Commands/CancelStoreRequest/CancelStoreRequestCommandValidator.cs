using FluentValidation;

namespace Zayyen.Application.StoreRequests.Commands.CancelStoreRequest;

public class CancelStoreRequestCommandValidator : AbstractValidator<CancelStoreRequestCommand>
{
    public CancelStoreRequestCommandValidator()
    {
        RuleFor(x => x.StoreId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
    }
}
