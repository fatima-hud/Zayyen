using FluentValidation;

namespace Zayyen.Application.SuperAdmins.Commands.RejectStoreRequest
{
    public class RejectStoreRequestCommandValidator : AbstractValidator<RejectStoreRequestCommand>
    {
        public RejectStoreRequestCommandValidator()
        {
            RuleFor(x => x.Dto).NotNull();
        }
    }
}
