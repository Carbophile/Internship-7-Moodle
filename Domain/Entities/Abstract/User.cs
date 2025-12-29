using Domain.Utilities;

namespace Domain.Entities.Abstract;

public abstract class User : Entity
{
    public const int MaxNameLength = 255;
    public const int MaxEmailLength = 255;
    public const int MaxPasswordLength = 255;

    public string FirstName
    {
        get;
        set
        {
            Validations.IsValidString(value, MaxNameLength);
            field = value;
        }
    }

    public string LastName
    {
        get;
        set
        {
            Validations.IsValidString(value, MaxNameLength);
            field = value;
        }
    }

    public string Email
    {
        get;
        set
        {
            Validations.IsValidEmail(value, MaxEmailLength);
            field = value;
        }
    }

    public string Password
    {
        get;
        set
        {
            Validations.IsValidString(value, MaxPasswordLength);
            field = value;
        }
    }
}