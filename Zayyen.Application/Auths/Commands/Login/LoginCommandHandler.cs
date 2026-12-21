
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Zayyen.Application.Dto.Authontication.Response;
using Zayyen.Application.Dto.LogIn.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.Helping;
using Zayyen.Core.Results;
using Zayyen.Infrastructure.Abstracts;

namespace Zayyen.Application.Auths.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<LogInResponse>>
{
    private readonly IUserRepository _userRepository;
    private readonly SignInManager<User> _signInManager;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly UserManager<User> _userManager;
    private readonly JwtSettings _jwtSettings;

    public LoginCommandHandler(
        IUserRepository userRepository,
        SignInManager<User> signInManager,
        IRefreshTokenRepository refreshTokenRepository,
        UserManager<User> userManager,
        IOptions<JwtSettings> jwtSettings)
    {
        _userRepository = userRepository;
        _signInManager = signInManager;
        _refreshTokenRepository = refreshTokenRepository;
        _userManager = userManager;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<Result<LogInResponse>> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get active user
        var user = await _userRepository.GetActiveUserByEmailAsync(
            request.Email,
            cancellationToken);

        if (user is null)
        {
            return Result<LogInResponse>.UnAuthorized(
                "الايميل او كلمة المرور غير صحيحة");
        }

        // 2. Check account status
        if (user.IsBanned)
        {
            return Result<LogInResponse>.Failure(
                "المستخدم محظور",
                failureType: ResultFailureType.Forbidden);
        }

        if (!user.EmailConfirmed)
        {
            return Result<LogInResponse>.BadRequest(
                "الايميل غير مؤكد");
        }

        // 3. Verify password
        var passwordResult = await _signInManager.CheckPasswordSignInAsync(
            user,
            request.Password,
            lockoutOnFailure: false);

        if (!passwordResult.Succeeded)
        {
            return Result<LogInResponse>.UnAuthorized(
                "الايميل او كلمة المرور غير صحيحة");
        }

        // 4. Get roles once
        var roles = await _userManager.GetRolesAsync(user);

        var rolesDto = roles
            .Select(role => new GetRolesDto
            {
                Name = role
            })
            .ToList();

        // 5. Remove old refresh tokens
        await RemoveOldRefreshTokensAsync(user.Id, cancellationToken);

        // 6. Generate JWT and refresh token
        var jwtAuthResult = await GenerateTokensAsync(
            user,
            roles,
            cancellationToken);

        // 7. Build response
        var response = new LogInResponse
        {
            JwtAuthResult = jwtAuthResult,
            GetRoles = rolesDto
        };

        return Result<LogInResponse>.Success(response);
    }

    private async Task<JwtAuthResult> GenerateTokensAsync(
        User user,
        IList<string> roles,
        CancellationToken cancellationToken)
    {
        var jwtToken = GenerateJwtToken(user, roles);

        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(jwtToken);

        var refreshToken = CreateRefreshToken(user.UserName!);

        var userRefreshToken = new UserRefreshToken
        {
            UserId = user.Id,
            RefreshToken = refreshToken.RefreshTokenString,
            CreatesOn = DateTime.UtcNow,
            ExpiresOn = refreshToken.ExpireIn
        };

        await _refreshTokenRepository.AddAsync(
            userRefreshToken,
            cancellationToken);

        return new JwtAuthResult
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }

    private async Task RemoveOldRefreshTokensAsync(
        string userId,
        CancellationToken cancellationToken)
    {
        var oldTokens = await _refreshTokenRepository.GetByUserIdAsync(
            userId,
            cancellationToken);

        foreach (var token in oldTokens)
        {
            await _refreshTokenRepository.DeleteAsync(
                token,
                cancellationToken);
        }
    }

    private JwtSecurityToken GenerateJwtToken(
        User user,
        IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.UserName ?? string.Empty),
            new(ClaimTypes.NameIdentifier, user.Id),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        claims.AddRange(
            roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var secretKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

        var signingCredentials = new SigningCredentials(
            secretKey,
            SecurityAlgorithms.HmacSha256);

        return new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(
                _jwtSettings.AccessTokenExpireMinute),
            signingCredentials: signingCredentials);
    }

    private RefreshTokenResult CreateRefreshToken(string username)
    {
        return new RefreshTokenResult
        {
            UserName = username,
            ExpireIn = DateTime.UtcNow.AddDays(
                _jwtSettings.RefreshTokenExpireDay),
            RefreshTokenString = GenerateRefreshTokenString()
        };
    }

    private static string GenerateRefreshTokenString()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(32);

        return Convert.ToBase64String(randomBytes);
    }
}
