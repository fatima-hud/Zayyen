using FluentValidation;

namespace Zayyen.Application.StoreRequests.Commands.UpdateStoreRequest;

public class UpdateStoreRequestCommandValidator : AbstractValidator<UpdateStoreRequestCommand>
{
    public UpdateStoreRequestCommandValidator()
    {
        RuleFor(x => x.StoreId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
    }
}
