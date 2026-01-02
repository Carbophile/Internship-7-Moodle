using System.Net.Mail;
using Domain.Exceptions;

namespace Domain.Utilities;

internal static class Validations
{
    internal static void IsValidString(string value, int maxLength, int minLength = 0)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength || value.Length < minLength)
            throw new DomainValidationException("String does not conform to length requirements");
    }

    internal static void IsValidEmail(string value, int maxLength)
    {
        IsValidString(value, maxLength);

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

    internal static void IsValidPassword(string value, int maxLength, int mingLength)
    {
        IsValidString(value, maxLength, mingLength);

        if (!value.Any(char.IsUpper) || !value.Any(char.IsLower) || !value.Any(char.IsDigit))
            throw new DomainValidationException("Password is not valid");
    }

    internal static void IsValidUrl(string value, int maxLength)
    {
        IsValidString(value, maxLength);

        if (!Uri.TryCreate(value, UriKind.Absolute, out var uriResult))
            throw new DomainValidationException("Url is not valid");

        if (!(uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps))
            throw new DomainValidationException("Url is not valid");
    }
}