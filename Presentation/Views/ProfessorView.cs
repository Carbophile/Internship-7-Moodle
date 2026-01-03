using Application.Interfaces;
using Presentation.Core;

namespace Presentation.Views;

public class ProfessorView
{
    private readonly ICourseService _courseService;
    private readonly IUserService _userService;
    private readonly ChatView _chatView;
    private readonly Session _session;

    public ProfessorView(ICourseService courseService, IUserService userService, ChatView chatView, Session session)
    {
        _courseService = courseService;
        _userService = userService;
        _chatView = chatView;
        _session = session;
    }

    public async Task ShowDashboardAsync()
    {
        while (_session.IsLoggedIn)
        {
            var options = new List<string> { "My Courses", "Course Management", "Private Chat", "Logout" };
            int choice = MenuHandler.ShowMenu($"Professor Dashboard - {_session.CurrentUser!.FirstName}", options);

            switch (choice)
            {
                case 0:
                    await ShowMyCoursesAsync(false); 
                    break;
                case 1:
                    await ShowMyCoursesAsync(true); 
                    break;
                case 2:
                    await _chatView.ShowMenuAsync();
                    break;
                case 3:
                case -1:
                    _session.Logout();
                    break;
            }
        }
    }

    private async Task ShowMyCoursesAsync(bool isManagement)
    {
        var result = await _courseService.GetTeachingCoursesAsync(_session.CurrentUser!.Id);
        if (!result.Succeeded)
        {
            Console.WriteLine($"Error: {string.Join(", ", result.Errors)}");
            Console.ReadKey();
            return;
        }

        var courses = result.Data!;
        if (!courses.Any())
        {
            Console.WriteLine("You are not teaching any courses.");
            Console.ReadKey();
            return;
        }

        while (true)
        {
            var options = courses.Select(c => c.Title).ToList();
            options.Add("Back");

            int choice = MenuHandler.ShowMenu(isManagement ? "Course Management" : "My Courses", options);
            if (choice == -1 || choice == options.Count - 1) return;

            if (isManagement)
                await ManageCourseAsync(courses[choice].Id);
            else
                await ShowCourseDetailsAsync(courses[choice].Id);
        }
    }

    private async Task ShowCourseDetailsAsync(Guid courseId)
    {
        var result = await _courseService.GetCourseDetailsAsync(courseId);
        if (!result.Succeeded) return;

        var course = result.Data!;
        Console.Clear();
        Console.WriteLine($"Course: {course.Title}");
        
        Console.WriteLine("\nSTUDENTS (Alphabetical):");
        foreach(var s in course.Students.OrderBy(st => st.LastName).ThenBy(st => st.FirstName))
        {
            Console.WriteLine($"- {s.LastName}, {s.FirstName} ({s.Email})");
        }

        Console.WriteLine("\nNOTIFICATIONS (Chronological):");
        foreach(var n in course.Notifications.OrderByDescending(n => n.CreatedAt))
        {
            Console.WriteLine($"[{n.CreatedAt}] {n.Title}");
        }

        Console.WriteLine("\nMATERIALS (Chronological):");
        foreach(var m in course.Materials.OrderByDescending(m => m.CreatedAt))
        {
            Console.WriteLine($"[{m.CreatedAt}] {m.Name}");
        }

        Console.WriteLine("\nPress any key to go back...");
        Console.ReadKey();
    }

    private async Task ManageCourseAsync(Guid courseId)
    {
        while (true)
        {
            var options = new List<string> { "Add Student", "Post Notification", "Add Material", "Back" };
            int choice = MenuHandler.ShowMenu("Manage Course", options);

            switch (choice)
            {
                case 0:
                    await AddStudentToCourseAsync(courseId);
                    break;
                case 1:
                    await PostNotificationAsync(courseId);
                    break;
                case 2:
                    await AddMaterialAsync(courseId);
                    break;
                case 3:
                case -1:
                    return;
            }
        }
    }

    private async Task AddStudentToCourseAsync(Guid courseId)
    {
        var allUsersResult = await _userService.GetAllUsersAsync();
        if (!allUsersResult.Succeeded) return;

        var students = allUsersResult.Data!
            .Where(u => u.Role == "Student")
            .ToList();

        var options = students.Select(s => $"{s.FirstName} {s.LastName} ({s.Email})").ToList();
        options.Add("Back");

        int choice = MenuHandler.ShowMenu("Select Student to Add", options);
        if (choice == -1 || choice == options.Count - 1) return;

        var result = await _courseService.AddStudentToCourseAsync(courseId, students[choice].Id);
        if (result.Succeeded)
            Console.WriteLine("Student added successfully.");
        else
            Console.WriteLine($"Failed: {string.Join(", ", result.Errors)}");
        Thread.Sleep(1000);
    }

    private async Task PostNotificationAsync(Guid courseId)
    {
        Console.Clear();
        string title = InputReader.ReadString("Title");
        string text = InputReader.ReadString("Text");

        var result = await _courseService.CreateNotificationAsync(courseId, title, text, _session.CurrentUser!.Id);
        if (result.Succeeded)
            Console.WriteLine("Notification posted.");
        else
            Console.WriteLine($"Failed: {string.Join(", ", result.Errors)}");
        Thread.Sleep(1000);
    }

    private async Task AddMaterialAsync(Guid courseId)
    {
        Console.Clear();
        string name = InputReader.ReadString("Material Name");
        string url = InputReader.ReadString("URL", 
            s => Uri.TryCreate(s, UriKind.Absolute, out _), 
            "Invalid URL format.");

        var result = await _courseService.CreateMaterialAsync(courseId, name, url, _session.CurrentUser!.Id);
        if (result.Succeeded)
            Console.WriteLine("Material added.");
        else
            Console.WriteLine($"Failed: {string.Join(", ", result.Errors)}");
        Thread.Sleep(1000);
    }
}