using FluentValidation;

namespace Zayyen.Application.SuperAdmins.Commands.UnbanUser
{
    public class UnbanUserCommandValidator : AbstractValidator<UnbanUserCommand>
    {
        public UnbanUserCommandValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
        }
    }
}
