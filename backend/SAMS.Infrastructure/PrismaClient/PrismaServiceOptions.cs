namespace SAMS.Infrastructure.PrismaClient;

public sealed class PrismaServiceOptions
{
    public const string SectionName = "PrismaService";

    public string BaseUrl { get; set; } = "http://127.0.0.1:4001";
    public string ServiceAuthSecret { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}

