using Microsoft.Extensions.Options;
using SAMS.Application.DTOs;
using SAMS.Application.Exceptions;
using SAMS.Application.Interfaces;
using SAMS.Application.Services;
using SAMS.Application.Validators;
using SAMS.Core.Interfaces;
using SAMS.Infrastructure.Authentication;
using Xunit;

namespace SAMS.Tests;

public sealed class AuthenticationTests
{
    private sealed class FixedDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 12, 12, 12, 0, 0, DateTimeKind.Utc);
    }

    private sealed class FakePrismaApiClient : IPrismaApiClient
    {
        private readonly Func<string, object?, object> _handler;

        public FakePrismaApiClient(Func<string, object?, object> handler)
        {
            _handler = handler;
        }

        public Task<TResponse> GetAsync<TResponse>(string relativePath, CancellationToken cancellationToken = default) =>
            Task.FromResult((TResponse)_handler(relativePath, null));

        public Task<TResponse> PostAsync<TRequest, TResponse>(string relativePath, TRequest payload, CancellationToken cancellationToken = default) =>
            Task.FromResult((TResponse)_handler(relativePath, payload));

        public Task<TResponse> PutAsync<TRequest, TResponse>(string relativePath, TRequest payload, CancellationToken cancellationToken = default) =>
            Task.FromResult((TResponse)_handler(relativePath, payload));

        public Task DeleteAsync(string relativePath, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    [Fact]
    public void PasswordHasher_HashesAndVerifiesCorrectly()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var hash = hasher.HashPassword("HaramayaSAMS#2026");

        Assert.True(hasher.VerifyPassword("HaramayaSAMS#2026", hash));
        Assert.False(hasher.VerifyPassword("WrongPassword", hash));
    }

    [Fact]
    public void LoginRequestValidator_FlagsInvalidInputs()
    {
        var errors = LoginRequestValidator.Validate(new LoginRequestDto
        {
            Email = "not-an-email",
            Password = ""
        });

        Assert.Equal(2, errors.Count);
    }

    [Fact]
    public async Task AuthService_ReturnsJwtForValidActiveUser()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var storedHash = hasher.HashPassword("ValidPass123!");
        var fakePrisma = new FakePrismaApiClient((_, _) => new InternalUserAuthDto
        {
            UserId = 1,
            FirstName = "Abebe",
            LastName = "Kebede",
            Email = "abebe@haramaya.edu.et",
            PasswordHash = storedHash,
            IsActive = true,
            Roles = new[] { "System Administrator" }
        });

        var jwtOptions = Options.Create(new JwtSettings
        {
            SecretKey = "TEST_ONLY_SIGNING_KEY_AT_LEAST_32_CHARS_LONG",
            Issuer = "SAMS.API",
            Audience = "SAMS.Frontend",
            ExpirationMinutes = 60
        });

        var jwtService = new JwtTokenService(jwtOptions, new FixedDateTimeProvider());
        var authService = new AuthService(fakePrisma, hasher, jwtService);

        var response = await authService.LoginAsync(new LoginRequestDto
        {
            Email = "abebe@haramaya.edu.et",
            Password = "ValidPass123!"
        });

        Assert.False(string.IsNullOrWhiteSpace(response.AccessToken));
        Assert.Equal("abebe@haramaya.edu.et", response.User.Email);
        Assert.Contains("System Administrator", response.User.Roles);
    }

    [Fact]
    public async Task AuthService_Throws401WhenUserIsInactive()
    {
        var hasher = new Pbkdf2PasswordHasher();
        var fakePrisma = new FakePrismaApiClient((_, _) => new InternalUserAuthDto
        {
            UserId = 2,
            FirstName = "Inactive",
            LastName = "User",
            Email = "inactive@haramaya.edu.et",
            PasswordHash = hasher.HashPassword("ValidPass123!"),
            IsActive = false,
            Roles = new[] { "Instructor" }
        });

        var jwtService = new JwtTokenService(
            Options.Create(new JwtSettings
            {
                SecretKey = "TEST_ONLY_SIGNING_KEY_AT_LEAST_32_CHARS_LONG",
                Issuer = "SAMS.API",
                Audience = "SAMS.Frontend",
                ExpirationMinutes = 60
            }),
            new FixedDateTimeProvider());

        var authService = new AuthService(fakePrisma, hasher, jwtService);

        var ex = await Assert.ThrowsAsync<AppException>(() =>
            authService.LoginAsync(new LoginRequestDto
            {
                Email = "inactive@haramaya.edu.et",
                Password = "ValidPass123!"
            }));

        Assert.Equal(401, ex.StatusCode);
    }
}

