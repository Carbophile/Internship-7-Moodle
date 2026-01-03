using Application.Common.Interfaces;
using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class CourseService : ICourseService
{
    private readonly IApplicationDbContext _context;

    public CourseService(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<CourseDto>>> GetEnrolledCoursesAsync(Guid studentId)
    {
        var student = await _context.Students
            .Include(s => s.EnrolledCourses)
            .ThenInclude(c => c.Professor)
            .FirstOrDefaultAsync(s => s.Id == studentId);

        if (student == null)
        {
            return Result<List<CourseDto>>.Failure("Student not found.");
        }

        var courses = student.EnrolledCourses
            .Select(c => new CourseDto(c.Id, c.Title, c.Description, $"{c.Professor.FirstName} {c.Professor.LastName}"))
            .ToList();

        return Result<List<CourseDto>>.Success(courses);
    }

    public async Task<Result<List<CourseDto>>> GetTeachingCoursesAsync(Guid professorId)
    {
        var professor = await _context.Professors
            .Include(p => p.TeachingCourses)
            .FirstOrDefaultAsync(p => p.Id == professorId);

        if (professor == null)
        {
            return Result<List<CourseDto>>.Failure("Professor not found.");
        }

        var courses = professor.TeachingCourses
            .Select(c => new CourseDto(c.Id, c.Title, c.Description, $"{professor.FirstName} {professor.LastName}"))
            .ToList();

        return Result<List<CourseDto>>.Success(courses);
    }

    public async Task<Result<CourseDetailsDto>> GetCourseDetailsAsync(Guid courseId)
    {
        var course = await _context.Courses
            .Include(c => c.Notifications)
            .Include(c => c.Material)
            .Include(c => c.Students)
            .Include(c => c.Professor)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
        {
            return Result<CourseDetailsDto>.Failure("Course not found.");
        }

        var notifications = course.Notifications
            .OrderByDescending(n => n.CreatedOn) 
            .Select(n => new NotificationDto(n.Id, n.Title, n.Text, n.CreatedOn, $"{course.Professor.FirstName} {course.Professor.LastName}"))
            .ToList();

        var materials = course.Material
            .OrderByDescending(m => m.CreatedOn)
            .Select(m => new MaterialDto(m.Id, m.Name, m.Url, m.CreatedOn))
            .ToList();

        var students = course.Students
            .OrderBy(s => s.LastName)
            .ThenBy(s => s.FirstName)
            .Select(s => new UserDto(s.Id, s.FirstName, s.LastName, s.Email, "Student"))
            .ToList();

        return Result<CourseDetailsDto>.Success(new CourseDetailsDto(
            course.Id,
            course.Title,
            course.Description,
            notifications,
            materials,
            students
        ));
    }

    public async Task<Result> AddStudentToCourseAsync(Guid courseId, Guid studentId)
    {
        var course = await _context.Courses
            .Include(c => c.Students)
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
            return Result.Failure("Course not found.");

        var student = await _context.Students.FindAsync(studentId);
        if (student == null)
            return Result.Failure("Student not found.");

        if (course.Students.Any(s => s.Id == studentId))
        {
            return Result.Failure("Student is already enrolled.");
        }

        course.Students.Add(student);
        await _context.SaveChangesAsync(CancellationToken.None);

        return Result.Success();
    }

    public async Task<Result> CreateNotificationAsync(Guid courseId, string title, string text, Guid professorId)
    {
        var course = await _context.Courses
            .Include(c => c.Professor)
            .FirstOrDefaultAsync(c => c.Id == courseId);
            
        if (course == null) return Result.Failure("Course not found.");

        if (course.Professor.Id != professorId)
        {
             return Result.Failure("You are not the professor of this course.");
        }

        
        try 
        {
            var notification = new Notification(title, text, course);
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync(CancellationToken.None);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("An error occurred while saving the changes.");
        }
    }

    public async Task<Result> CreateMaterialAsync(Guid courseId, string name, string url, Guid professorId)
    {
        var course = await _context.Courses.FindAsync(courseId);
        if (course == null) return Result.Failure("Course not found.");

        try
        {
            var material = new Material(name, url, course);
            _context.Materials.Add(material);
            await _context.SaveChangesAsync(CancellationToken.None);
            return Result.Success();
        }
        catch (Exception)
        {
            return Result.Failure("An error occurred while saving the changes.");
        }
    }
}