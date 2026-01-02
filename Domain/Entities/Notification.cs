using Domain.Utilities;

namespace Domain.Entities;

public class Notification
{
    public const int MaxTitleLength = 255;
    public const int MaxDescriptionLength = 255;

    public Notification(string title, string text, Course course)
    {
        Title = title;
        Text = text;
        Course = course;
    }

    public string Title
    {
        get;
        set
        {
            Validations.IsValidString(value, MaxTitleLength);
            field = value;
        }
    }

    public string Text
    {
        get;
        set
        {
            Validations.IsValidString(value, MaxDescriptionLength);
            field = value;
        }
    }

    public Course Course { get; set; }
}