using FluentValidation;

namespace Zayyen.Application.SuperAdmins.Commands.RevokeToken
{
    public class RevokeTokenCommandValidator : AbstractValidator<RevokeTokenCommand>
    {
        public RevokeTokenCommandValidator()
        {
            RuleFor(x => x.UserId).NotEmpty();
        }
    }
}
