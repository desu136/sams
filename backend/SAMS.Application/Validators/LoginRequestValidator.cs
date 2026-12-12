using System.Net.Mail;
using SAMS.Application.DTOs;

namespace SAMS.Application.Validators;

public static class LoginRequestValidator
{
    public static IReadOnlyCollection<string> Validate(LoginRequestDto? request)
    {
        if (request is null)
        {
            return new[] { "Request body is required." };
        }

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors.Add("Email is required.");
        }
        else if (!IsValidEmail(request.Email))
        {
            errors.Add("Email must be a valid email address.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            errors.Add("Password is required.");
        }

        return errors;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var address = new MailAddress(email);
            return string.Equals(address.Address, email.Trim(), StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}

