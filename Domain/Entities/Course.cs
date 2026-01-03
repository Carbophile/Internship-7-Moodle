using Domain.Entities.Abstract;
using Domain.Utilities;

namespace Domain.Entities;

public class Course : Entity
{
    public const int MaxNameLength = 255;
    public const int MaxDescriptionLength = 255;

    public readonly ICollection<Material> Material = new List<Material>();
    public readonly ICollection<Notification> Notifications = new List<Notification>();

    public readonly ICollection<Student> Students = new List<Student>();

    public Course(string title, string description, Professor professor)
    {
        Title = title;
        Description = description;
        Professor = professor;
    }

    protected Course()
    {
    }

    public string Title
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxNameLength);
            field = value;
        }
    }

    public string Description
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxDescriptionLength);
            field = value;
        }
    }

    public Professor Professor { get; set; }
}