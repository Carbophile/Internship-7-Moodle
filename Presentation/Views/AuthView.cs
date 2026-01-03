using System.Text.RegularExpressions;
using Application.Interfaces;
using Presentation.Core;

namespace Presentation.Views;

public class AuthView
{
    private readonly IAuthService _authService;
    private readonly Session _session;

    public AuthView(IAuthService authService, Session session)
    {
        _authService = authService;
        _session = session;
    }

    public async Task ShowAsync()
    {
        while (!_session.IsLoggedIn)
        {
            var options = new List<string> { "Login", "Register", "Exit" };
            int choice = MenuHandler.ShowMenu("Welcome to Internship Moodle", options);

            switch (choice)
            {
                case 0:
                    await LoginAsync();
                    break;
                case 1:
                    await RegisterAsync();
                    break;
                case 2:
                case -1:
                    Environment.Exit(0);
                    break;
            }
        }
    }

    private async Task LoginAsync()
    {
        Console.Clear();
        Console.WriteLine("Login");
        string email = InputReader.ReadString("Email");
        string password = InputReader.ReadPassword("Password");

        var result = await _authService.LoginAsync(email, password);

        if (result.Succeeded)
        {
            _session.Login(result.Data!);
            Console.WriteLine($"Welcome {result.Data!.FirstName}!");
            Thread.Sleep(1000);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Login failed: {string.Join(", ", result.Errors)}");
            Console.WriteLine("Please wait 30 seconds...");
            Console.ResetColor();
            Thread.Sleep(30000);
        }
    }

    private async Task RegisterAsync()
    {
        Console.Clear();
        Console.WriteLine("Register");

        string email = InputReader.ReadString("Email", 
            s => Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"), 
            "Invalid email format (example@domain.com)");

        string firstName = InputReader.ReadString("First Name");
        string lastName = InputReader.ReadString("Last Name");
        
        string password;
        while (true)
        {
            password = InputReader.ReadPassword("Password");
            string confirm = InputReader.ReadPassword("Confirm Password");
            if (password == confirm) break;
            Console.WriteLine("Passwords do not match. Try again.");
        }

        if (!DoCaptcha()) return;

        var result = await _authService.RegisterAsync(firstName, lastName, email, password);

        if (result.Succeeded)
        {
            Console.WriteLine("Registration successful! You can now login.");
            Thread.Sleep(1500);
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Registration failed: {string.Join(", ", result.Errors)}");
            Console.ResetColor();
            Console.ReadKey();
        }
    }

    private bool DoCaptcha()
    {
        string captcha = GenerateCaptcha();
        Console.WriteLine($"CAPTCHA: {captcha}");
        string input = InputReader.ReadString("Enter CAPTCHA");
        
        if (input == captcha) return true;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Incorrect CAPTCHA.");
        Console.ResetColor();
        Console.ReadKey();
        return false;
    }

    private string GenerateCaptcha()
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var random = new Random();
        while (true)
        {
            var result = new string(Enumerable.Repeat(chars, 6)
                .Select(s => s[random.Next(s.Length)]).ToArray());
            
            if (result.Any(char.IsLetter) && result.Any(char.IsDigit))
                return result;
        }
    }
}