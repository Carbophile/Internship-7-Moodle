using Domain.Utilities;

namespace Domain.Entities.Abstract;

public abstract class User : Entity
{
    public const int MaxNameLength = 255;
    public const int MaxEmailLength = 255;
    public const int MaxPasswordLength = 255;
    public const int MinPasswordLength = 8;

    public readonly ICollection<Message> ReceivedMessages = new List<Message>();

    public readonly ICollection<Message> SentMessages = new List<Message>();

    protected User(string firstName, string lastName, string email, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
    }

    protected User()
    {
    }

    public string FirstName
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxNameLength);
            field = value;
        }
    }

    public string LastName
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxNameLength);
            field = value;
        }
    }

    public string Email
    {
        get;
        set
        {
            Validations.ValidateEmail(value, MaxEmailLength);
            field = value;
        }
    }

    public string Password
    {
        get;
        set
        {
            Validations.ValidatePassword(value, MaxPasswordLength, MinPasswordLength);
            field = value;
        }
    }
}