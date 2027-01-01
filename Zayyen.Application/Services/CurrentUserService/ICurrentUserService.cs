using System;
using System.Collections.Generic;
using System.Text;

namespace Zayyen.Application.Services.CurrentUserService
{
    public interface ICurrentUserService
    {
        string? UserId { get; }
        void SetUserId(string userId);
        public Task<Result> CheckOwnerAsync(string userId, int productId, CancellationToken cancellationToken);

    }
}
