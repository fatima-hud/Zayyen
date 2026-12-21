
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Zayyen.Application.Dto.Authontication.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.Helping;
using Zayyen.Infrastructure.Abstracts;

namespace Zayyen.Application.Auths.Commands.RefreshToken
{
    public class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
    {
        private readonly UserManager<User> _userManager;
        private readonly JwtSettings _jwtSettings;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        public RefreshTokenCommandHandler(
            UserManager<User> userManager,
            IOptions<JwtSettings> jwtSettings,
            IRefreshTokenRepository refreshTokenRepository)
        {
            _userManager = userManager;
            _jwtSettings = jwtSettings.Value;
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<Result<AuthResponse>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            try
            {
              
                var principal = GetPrincipalFromExpiredToken(
                    request.AccessToken);

                var userId = principal.FindFirstValue(
                    ClaimTypes.NameIdentifier);

                if (string.IsNullOrEmpty(userId))
                    return Result<AuthResponse>.BadRequest(
                        "Invalid Access Token");

                
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                    return Result<AuthResponse>.NotFound(
                        "User Not Found");

               
                var oldRefreshToken =
                    await _refreshTokenRepository.GetByRefreshTokenAsync(
                        request.RefreshToken,
                        cancellationToken);

                
                if (oldRefreshToken == null)
                    return Result<AuthResponse>.BadRequest(
                        "Invalid Refresh Token");

                if (oldRefreshToken.UserId != user.Id)
                    return Result<AuthResponse>.BadRequest(
                        "Refresh Token does not belong to this user");

                if (oldRefreshToken.ExpiresOn <= DateTime.UtcNow)
                    return Result<AuthResponse>.BadRequest(
                        "Refresh Token Expired");

                if (oldRefreshToken.IsRevoked)
                    return Result<AuthResponse>.BadRequest(
                        "Refresh Token Revoked");

                cancellationToken.ThrowIfCancellationRequested();

              
                var newTokens = await GetJWTAndRefreshToken(
                    user,
                    cancellationToken);

                // 6. Delete old Refresh Token
                await _refreshTokenRepository.DeleteAsync(
                    oldRefreshToken,
                    cancellationToken);

                // 7. Return new tokens
                var response = new AuthResponse
                {
                    AccessToken = newTokens.AccessToken,
                    RefreshToken = newTokens.RefreshToken.RefreshTokenString,
                    ExpiresIn = newTokens.RefreshToken.ExpireIn
                };

                return Result<AuthResponse>.Success(response);
            }
         
            catch (Exception ex)
            {
                return Result<AuthResponse>.BadRequest(
                    "Invalid Access Token");
            }
        }

        // Validate Access Token and extract Claims
        private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = _jwtSettings.validateIssuer,
                ValidateAudience = _jwtSettings.validateAudience,

                // Always validate the signing key
                ValidateIssuerSigningKey = true,

                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(_jwtSettings.SecretKey)),

                // Allow expired Access Tokens during refresh
                ValidateLifetime = false,

                RequireExpirationTime = true
            };

            var tokenHandler = new JwtSecurityTokenHandler();

            var principal = tokenHandler.ValidateToken(
                token,
                tokenValidationParameters,
                out var securityToken);

            if (securityToken is not JwtSecurityToken jwtSecurityToken ||
                !string.Equals(
                    jwtSecurityToken.Header.Alg,
                    SecurityAlgorithms.HmacSha256,
                    StringComparison.Ordinal))
            {
                throw new SecurityTokenException("Invalid token");
            }

            return principal;
        }
      

        private async Task<JwtAuthResult> GetJWTAndRefreshToken(
            User user,
            CancellationToken cancellationToken)
        {
         
            var accessToken = await GenerateJwtToken(user);

            var accessTokenString =
                new JwtSecurityTokenHandler().WriteToken(accessToken);

          
            var refreshToken = GetRefreshToken(user.UserName!);

          
            var userRefreshToken = new UserRefreshToken
            {
                CreatesOn = DateTime.UtcNow,
                ExpiresOn = refreshToken.ExpireIn,
                RefreshToken = refreshToken.RefreshTokenString,
                UserId = user.Id
            };

            await _refreshTokenRepository.AddAsync(
                userRefreshToken,
                cancellationToken);

            return new JwtAuthResult
            {
                RefreshToken = refreshToken,
                AccessToken = accessTokenString
            };
        }

        // Generate JWT Access Token
        private async Task<JwtSecurityToken> GenerateJwtToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var secretKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials = new SigningCredentials(
                secretKey,
                SecurityAlgorithms.HmacSha256Signature);

            var jwtToken = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    _jwtSettings.AccessTokenExpireMinute),
                signingCredentials: credentials
            );

            return jwtToken;
        }

      
        private RefreshTokenResult GetRefreshToken(string username)
        {
            return new RefreshTokenResult
            {
                UserName = username,

                ExpireIn = DateTime.UtcNow.AddDays(
                    _jwtSettings.RefreshTokenExpireDay),

                RefreshTokenString = GenerateRefreshToken()
            };
        }

      
        private string GenerateRefreshToken()
        {
            var randomNumber = RandomNumberGenerator.GetBytes(32);

            return Convert.ToBase64String(randomNumber);
        }
    }
}
