using Application.Common.Models;
using Application.DTOs;
using Application.Interfaces;
using Presentation.Core;
using System.Text.RegularExpressions;

namespace Presentation.Views;

public class AdminView
{
    private readonly IUserService _userService;
    private readonly IStatisticsService _statisticsService;
    private readonly ChatView _chatView;
    private readonly Session _session;

    public AdminView(IUserService userService, IStatisticsService statisticsService, ChatView chatView, Session session)
    {
        _userService = userService;
        _statisticsService = statisticsService;
        _chatView = chatView;
        _session = session;
    }

    public async Task ShowDashboardAsync()
    {
        while (_session.IsLoggedIn)
        {
            var options = new List<string> { "User Management", "Statistics", "Private Chat", "Logout" };
            int choice = MenuHandler.ShowMenu($"Admin Dashboard - {_session.CurrentUser!.FirstName}", options);

            switch (choice)
            {
                case 0:
                    await UserManagementMenuAsync();
                    break;
                case 1:
                    await ShowStatisticsAsync();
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

    private async Task UserManagementMenuAsync()
    {
        while (true)
        {
            var options = new List<string> { "Manage Students", "Manage Professors", "Back" };
            int choice = MenuHandler.ShowMenu("User Management", options);

            if (choice == -1 || choice == 2) return;

            string role = choice == 0 ? "Student" : "Professor";
            await ManageUsersByRoleAsync(role);
        }
    }

    private async Task ManageUsersByRoleAsync(string role)
    {
        var result = await _userService.GetAllUsersAsync();
        if (!result.Succeeded) return;

        var users = result.Data!.Where(u => u.Role == role).ToList();
        
        if (!users.Any())
        {
            Console.WriteLine($"No {role}s found.");
            Console.ReadKey();
            return;
        }

        while (true)
        {
            var options = users.Select(u => $"{u.FirstName} {u.LastName} ({u.Email})").ToList();
            options.Add("Back");

            int choice = MenuHandler.ShowMenu($"Select {role}", options);
            if (choice == -1 || choice == options.Count - 1) return;

            await ManageSingleUserAsync(users[choice]);
            // Refresh list
            return; 
        }
    }

    private async Task ManageSingleUserAsync(UserDto user)
    {
        var options = new List<string> { "Delete User", "Edit Email", "Change Role", "Back" };
        int choice = MenuHandler.ShowMenu($"Manage {user.FirstName} {user.LastName}", options);

        switch (choice)
        {
            case 0:
                await DeleteUserAsync(user.Id);
                break;
            case 1:
                await EditEmailAsync(user.Id);
                break;
            case 2:
                await ChangeRoleAsync(user);
                break;
        }
    }

    private async Task DeleteUserAsync(Guid userId)
    {
        Console.Clear();
        Console.WriteLine("Are you sure? (y/n)");
        if (Console.ReadKey().Key != ConsoleKey.Y) return;

        var result = await _userService.DeleteUserAsync(userId);
        if (result.Succeeded) Console.WriteLine("\nUser deleted.");
        else
        {
            Console.WriteLine($"\nFailed: {string.Join(", ", result.Errors)}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        Thread.Sleep(1000);
    }

    private async Task EditEmailAsync(Guid userId)
    {
        string newEmail = InputReader.ReadString("New Email", 
            s => Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), 
            "Invalid email format.");

        var result = await _userService.UpdateUserEmailAsync(userId, newEmail);
        if (result.Succeeded) Console.WriteLine("Email updated.");
        else Console.WriteLine($"Failed: {string.Join(", ", result.Errors)}");
        Thread.Sleep(1000);
    }

    private async Task ChangeRoleAsync(UserDto user)
    {
        Console.Clear();
        string newRole = user.Role == "Student" ? "Professor" : "Student";
        Console.WriteLine($"Change role to {newRole}? (y/n)");
        if (Console.ReadKey().Key != ConsoleKey.Y) return;

        var result = await _userService.ChangeUserRoleAsync(user.Id);
        if (result.Succeeded) Console.WriteLine("\nRole changed.");
        else
        {
            Console.WriteLine($"\nFailed: {string.Join(", ", result.Errors)}");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }
        Thread.Sleep(1000);
    }

    private async Task ShowStatisticsAsync()
    {
        while (true)
        {
            var options = new List<string> { "Today", "This Month", "Total", "Back" };
            int choice = MenuHandler.ShowMenu("Statistics", options);

            Result<StatisticsDto> result;
            switch (choice)
            {
                case 0: result = await _statisticsService.GetDailyStatisticsAsync(); break;
                case 1: result = await _statisticsService.GetMonthlyStatisticsAsync(); break;
                case 2: result = await _statisticsService.GetTotalStatisticsAsync(); break;
                case 3:
                case -1: return;
                default: return;
            }

            if (result.Succeeded)
            {
                PrintStats(result.Data!);
                Console.WriteLine("\nPress any key...");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine($"Error: {string.Join(", ", result.Errors)}");
                Console.ReadKey();
            }
        }
    }

    private void PrintStats(StatisticsDto stats)
    {
        Console.Clear();
        Console.WriteLine("STATISTICS");
        Console.WriteLine(new string('-', 20));
        
        Console.WriteLine("Users by Role:");
        foreach (var kvp in stats.UsersByRole)
        {
            Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }

        Console.WriteLine($"Total Courses: {stats.TotalCourses}");

        Console.WriteLine("\nTop 3 Courses (Students):");
        foreach (var c in stats.TopCourses)
        {
            Console.WriteLine($"  {c.Title}: {c.StudentCount}");
        }

        Console.WriteLine("\nTop 3 Users (Messages Sent):");
        foreach (var u in stats.TopUsers)
        {
            Console.WriteLine($"  {u.Name}: {u.MessageCount}");
        }
    }
}
