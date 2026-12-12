using SAMS.Core.Interfaces;

namespace SAMS.Infrastructure.ExternalServices;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}

