namespace Presentation.Core;

public static class InputReader
{
    public static string ReadString(string prompt, Func<string, bool>? validator = null, string errorMessage = "Invalid input.")
    {
        while (true)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input) && (validator == null || validator(input)))
            {
                return input;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(errorMessage);
            Console.ResetColor();
        }
    }

    public static string ReadPassword(string prompt)
    {
        Console.Write($"{prompt}: ");
        string password = "";
        while (true)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Enter) break;
            if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password = password[0..^1];
                    Console.Write("\b \b");
                }
            }
            else
            {
                password += key.KeyChar;
                Console.Write("*");
            }
        }
        Console.WriteLine();
        return password;
    }
}
