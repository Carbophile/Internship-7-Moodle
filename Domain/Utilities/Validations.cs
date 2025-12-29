using System.Net.Mail;
using Domain.Exceptions;

namespace Domain.Utilities;

internal static class Validations
{
    internal static void IsValidString(string value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maxLength)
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
}