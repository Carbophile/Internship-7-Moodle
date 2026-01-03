namespace Presentation.Core;

public static class MenuHandler
{
    public static int ShowMenu(string title, List<string> options)
    {
        Console.Clear();
        Console.WriteLine(title);
        Console.WriteLine(new string('-', title.Length));
        Console.WriteLine();

        int selectedIndex = 0;
        ConsoleKey key;

        do
        {
            var top = Console.CursorTop;
            for (int i = 0; i < options.Count; i++)
            {
                if (i == selectedIndex)
                {
                    Console.BackgroundColor = ConsoleColor.Gray;
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.WriteLine($"> {options[i]}");
                }
                else
                {
                    Console.ResetColor();
                    Console.WriteLine($"  {options[i]}");
                }
            }
            Console.ResetColor();

            key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.UpArrow)
            {
                selectedIndex--;
                if (selectedIndex < 0) selectedIndex = options.Count - 1;
            }
            else if (key == ConsoleKey.DownArrow)
            {
                selectedIndex++;
                if (selectedIndex >= options.Count) selectedIndex = 0;
            }
            else if (key == ConsoleKey.Escape)
            {
                return -1;
            }

            Console.SetCursorPosition(0, top);
        } while (key != ConsoleKey.Enter);

        return selectedIndex;
    }
}
