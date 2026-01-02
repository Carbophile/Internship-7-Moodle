using System.Net.Mail;
using Domain.Exceptions;

namespace Domain.Utilities;

internal static class Validations
{
    internal static void ValidateString(string value, int maxLength, int minLength = 0)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength || value.Length < minLength)
            throw new DomainValidationException("String does not conform to length requirements");
    }

    internal static void ValidateEmail(string value, int maxLength)
    {
        ValidateString(value, maxLength);

        try
        {
            var parsedAddress = new MailAddress(value);

            if (!(string.Equals(parsedAddress.Address, value, StringComparison.OrdinalIgnoreCase) &&
                  parsedAddress.Host.Contains('.')))
                throw new DomainValidationException("Email format is inconsistent with standard parsing");
        }
        catch (FormatException)
        {
            throw new DomainValidationException("Email address is not valid");
        }
    }

    internal static void ValidatePassword(string value, int maxLength, int mingLength)
    {
        ValidateString(value, maxLength, mingLength);

        if (!value.Any(char.IsUpper) || !value.Any(char.IsLower) || !value.Any(char.IsDigit))
            throw new DomainValidationException("Password is not valid");
    }

    internal static void ValidateUrl(string value, int maxLength)
    {
        ValidateString(value, maxLength);

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uriResult))
            throw new DomainValidationException("Url is not valid");

        if (!(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
            throw new DomainValidationException("Url is not valid");
    }
}