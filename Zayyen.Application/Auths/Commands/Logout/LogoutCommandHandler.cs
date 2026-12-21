using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Infrastructure.Abstracts;

namespace Zayyen.Application.Auths.Commands.Logout
{
    public class LogoutCommandHandler : IRequestHandler<LogoutCommand, Result>
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly ICurrentUserService _currentUserService;

        public LogoutCommandHandler(IRefreshTokenRepository refreshTokenRepository, ICurrentUserService currentUserService)
        {
            _refreshTokenRepository = refreshTokenRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(LogoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
                return Result.UnAuthorized("User not authenticated");

           
            var token = await _refreshTokenRepository.GetByRefreshTokenAsync(request.RefreshToken);
            if (token is null)
            {
                return Result.Failure("Refresh token not found.");
            }
            if (token.UserId != userId)
            {
                return Result.UnAuthorized("Unauthorized");
            }
            
            if (token.IsExpired)
            {
                return Result.BadRequest("Refresh token has expired");
            }
            if (token.IsRevoked)
            {
                return Result.BadRequest("Refresh token was already revoked");
            }
            
            token.RevokeOn = DateTime.UtcNow;
            await _refreshTokenRepository.UpdateAsync(token,cancellationToken);
            return Result.Success("تم تسجيل الخروج بنجاح");
        }
    }
}
