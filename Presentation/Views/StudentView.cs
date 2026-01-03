using Application.Interfaces;
using Presentation.Core;

namespace Presentation.Views;

public class StudentView
{
    private readonly ICourseService _courseService;
    private readonly ChatView _chatView;
    private readonly Session _session;

    public StudentView(ICourseService courseService, ChatView chatView, Session session)
    {
        _courseService = courseService;
        _chatView = chatView;
        _session = session;
    }

    public async Task ShowDashboardAsync()
    {
        while (_session.IsLoggedIn)
        {
            var options = new List<string> { "My Courses", "Private Chat", "Logout" };
            int choice = MenuHandler.ShowMenu($"Student Dashboard - {_session.CurrentUser!.FirstName}", options);

            switch (choice)
            {
                case 0:
                    await ShowMyCoursesAsync();
                    break;
                case 1:
                    await _chatView.ShowMenuAsync();
                    break;
                case 2:
                case -1:
                    _session.Logout();
                    break;
            }
        }
    }

    private async Task ShowMyCoursesAsync()
    {
        var result = await _courseService.GetEnrolledCoursesAsync(_session.CurrentUser!.Id);
        if (!result.Succeeded)
        {
            Console.WriteLine($"Error: {string.Join(", ", result.Errors)}");
            Console.ReadKey();
            return;
        }

        var courses = result.Data!;
        if (!courses.Any())
        {
            Console.WriteLine("You are not enrolled in any courses.");
            Console.ReadKey();
            return;
        }

        while (true)
        {
            var options = courses.Select(c => c.Title).ToList();
            options.Add("Back");

            int choice = MenuHandler.ShowMenu("My Courses", options);
            if (choice == -1 || choice == options.Count - 1) return;

            await ShowCourseDetailsAsync(courses[choice].Id);
        }
    }

    private async Task ShowCourseDetailsAsync(Guid courseId)
    {
        while (true)
        {
            var result = await _courseService.GetCourseDetailsAsync(courseId);
            if (!result.Succeeded)
            {
                Console.WriteLine($"Error: {string.Join(", ", result.Errors)}");
                Console.ReadKey();
                return;
            }

            var course = result.Data!;
            Console.Clear();
            Console.WriteLine($"Course: {course.Title}");
            Console.WriteLine($"Description: {course.Description}");
            Console.WriteLine(new string('-', 30));

            Console.WriteLine("NOTIFICATIONS:");
            if (!course.Notifications.Any()) Console.WriteLine("No notifications.");
            foreach (var n in course.Notifications)
            {
                Console.WriteLine($"[{n.CreatedAt}] {n.ProfessorName}: {n.Title}\n{n.Text}");
                Console.WriteLine("-");
            }

            Console.WriteLine(new string('=', 30));

            Console.WriteLine("MATERIALS:");
            if (!course.Materials.Any()) Console.WriteLine("No materials.");
            foreach (var m in course.Materials)
            {
                Console.WriteLine($"[{m.CreatedAt}] {m.Name} ({m.Url})");
            }

            Console.WriteLine(new string('-', 30));
            Console.WriteLine("Press any key to go back...");
            Console.ReadKey();
            return;
        }
    }
}