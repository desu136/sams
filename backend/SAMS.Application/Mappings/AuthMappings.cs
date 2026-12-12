using SAMS.Application.DTOs;

namespace SAMS.Application.Mappings;

public static class AuthMappings
{
    public static UserSummaryDto ToSummary(this InternalUserAuthDto source) =>
        new()
        {
            UserId = source.UserId,
            FirstName = source.FirstName,
            MiddleName = source.MiddleName,
            LastName = source.LastName,
            Email = source.Email,
            DepartmentId = source.DepartmentId,
            Roles = source.Roles
        };
}

