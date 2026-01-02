using Domain.Entities.Abstract;

namespace Domain.Entities;

public class Student : User
{
    public readonly ICollection<Course> EnrolledCourses = new List<Course>();

    public Student(string firstName, string lastName, string email, string password) : base(firstName, lastName, email,
        password)
    {
    }
}