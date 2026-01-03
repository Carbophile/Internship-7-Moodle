using Domain.Entities.Abstract;
using Domain.Utilities;

namespace Domain.Entities;

public class Message : Entity
{
    public const int MaxContentLength = 255;

    public Message(string content, User sender, User receiver)
    {
        Content = content;
        Sender = sender;
        Receiver = receiver;
    }

    protected Message()
    {
    }

    public string Content
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxContentLength);
            field = value;
        }
    }

    public User Sender { get; set; }

    public User Receiver { get; set; }
}