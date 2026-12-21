using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Services.CurrentUserService
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
    }
}
