namespace BAMS.UI;

public static class ConsoleHelper
{
    public static string ReadNonEmpty(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(input))
                return input;
            WriteError("Boş saxlamaq olmaz. Yenidən cəhd edin.");
        }
    }

    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Trim();
            if (int.TryParse(raw, out int value) && value >= min && value <= max)
                return value;
            WriteError($"Zəhmət olmasa {min} ilə {max} arasında tam ədəd daxil edin.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal min = 0.01m)
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Trim();
            if (decimal.TryParse(raw, out decimal value) && value >= min)
                return value;
            WriteError($"Zəhmət olmasa düzgün məbləğ daxil edin (minimum {min:F2}).");
        }
    }

    public static DateTime ReadDate(string prompt, string format = "yyyy-MM-dd")
    {
        while (true)
        {
            Console.Write(prompt);
            var raw = Console.ReadLine()?.Trim();
            if (DateTime.TryParseExact(raw, format, null, System.Globalization.DateTimeStyles.None, out DateTime date))
                return date;
            WriteError($"Zəhmət olmasa {format} formatında tarix daxil edin.");
        }
    }

    public static bool Confirm(string prompt)
    {
        Console.Write($"{prompt} (b/x): ");
        return Console.ReadLine()?.Trim().ToLower() == "b";
    }

    public static void WriteSuccess(string message) =>
        WriteColored($"  ✓ {message}", ConsoleColor.Green);

    public static void WriteError(string message) =>
        WriteColored($"  ✗ {message}", ConsoleColor.Red);

    public static void WriteInfo(string message) =>
        WriteColored($"  → {message}", ConsoleColor.Cyan);

    public static void WriteWarning(string message) =>
        WriteColored($"  ! {message}", ConsoleColor.Yellow);

    public static void PrintSeparator(char ch = '-', int width = 44) =>
        Console.WriteLine(new string(ch, width));

    public static void PrintHeader(string title)
    {
        Console.WriteLine();
        PrintSeparator('=');
        Console.WriteLine($"  {title.ToUpper()}");
        PrintSeparator('=');
    }

    public static void WaitForKey()
    {
        Console.WriteLine();
        WriteInfo("Davam etmək üçün istənilən düyməyə basın...");
        Console.ReadKey(true);
    }

    private static void WriteColored(string message, ConsoleColor color)
    {
        var prev = Console.ForegroundColor;
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ForegroundColor = prev;
    }
}