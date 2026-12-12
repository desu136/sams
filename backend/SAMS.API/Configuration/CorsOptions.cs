namespace SAMS.API.Configuration;

public sealed class CorsOptions
{
    public const string SectionName = "Cors";
    public string[] AllowedOrigins { get; set; } = new[] { "http://localhost:5173" };
}

