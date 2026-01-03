using Domain.Entities.Abstract;
using Domain.Utilities;

namespace Domain.Entities;

public class Material : Entity
{
    public const int MaxNameLength = 255;
    public const int MaxUrlLength = 255;

    public Material(string name, string url, Course course)
    {
        Name = name;
        Url = url;
        Course = course;
    }

    protected Material()
    {
    }

    public string Name
    {
        get;
        set
        {
            Validations.ValidateString(value, MaxNameLength);
            field = value;
        }
    }

    public string Url
    {
        get;
        set
        {
            Validations.ValidateUrl(value, MaxUrlLength);
            field = value;
        }
    }

    public Course Course { get; set; }
}