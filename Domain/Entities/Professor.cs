using Domain.Entities.Abstract;

namespace Domain.Entities;

public class Professor : User
{
    public readonly ICollection<Course> TeachingCourses = new List<Course>();

    public Professor(string firstName, string lastName, string email, string password)
        : base(firstName, lastName, email, password)
    {
    }
}