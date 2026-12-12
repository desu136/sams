namespace SAMS.Infrastructure.Authentication;

public sealed class JwtSettings
{
    public const string SectionName = "JwtSettings";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SAMS.API";
    public string Audience { get; set; } = "SAMS.Client";
    public int ExpirationMinutes { get; set; } = 60;
}

