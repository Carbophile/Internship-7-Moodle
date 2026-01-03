using Domain.Entities.Abstract;
using Domain.Utilities;

namespace Domain.Entities;

public class Notification : Entity
{
    public const int MaxTitleLength = 255;
    public const int MaxDescriptionLength = 255;

    public Notification(string title, string text, Course course)
    {
        Title = title;
        Text = text;
        Course = course;
    }

    protected Notification()
    {
    }

    public string Title
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxTitleLength);
            field = value;
        }
    }

    public string Text
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxDescriptionLength);
            field = value;
        }
    }

    public Course Course { get; set; }
}