using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Auths.Commands.Logout
{
    public class LogoutCommandValidator : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
           
            RuleFor(x => x.RefreshToken).NotEmpty();
                
        }
    }
}
