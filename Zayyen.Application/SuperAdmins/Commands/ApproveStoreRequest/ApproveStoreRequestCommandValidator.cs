using FluentValidation;

namespace Zayyen.Application.SuperAdmins.Commands.ApproveStoreRequest
{
    public class ApproveStoreRequestCommandValidator : AbstractValidator<ApproveStoreRequestCommand>
    {
        public ApproveStoreRequestCommandValidator()
        {
            RuleFor(x => x.RequestId).GreaterThan(0);
        }
    }
}
