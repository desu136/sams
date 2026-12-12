using SAMS.Application.DTOs;
using SAMS.Application.Exceptions;
using SAMS.Application.Interfaces;
using SAMS.Application.Mappings;
using SAMS.Application.Validators;

namespace SAMS.Application.Services;

public sealed class AuthService : IAuthService
{
    private readonly IPrismaApiClient _prismaApiClient;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        IPrismaApiClient prismaApiClient,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _prismaApiClient = prismaApiClient;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var validationErrors = LoginRequestValidator.Validate(request);
        if (validationErrors.Count > 0)
        {
            throw new AppException("Validation failed.", 400, validationErrors);
        }

        InternalUserAuthDto user;
        try
        {
            user = await _prismaApiClient.PostAsync<object, InternalUserAuthDto>(
                "/internal/users/lookup-auth",
                new { email = request.Email.Trim() },
                cancellationToken);
        }
        catch (PrismaServiceException ex) when (ex.StatusCode == 404)
        {
            throw new AppException("Invalid email or password.", 401);
        }

        if (!user.IsActive || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new AppException("Invalid email or password.", 401);
        }

        var summary = user.ToSummary();
        var (token, expiresAtUtc) = _jwtTokenService.GenerateToken(summary);

        return new LoginResponseDto
        {
            AccessToken = token,
            ExpiresAtUtc = expiresAtUtc,
            User = summary
        };
    }
}

