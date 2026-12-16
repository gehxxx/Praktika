namespace CSharpPracticum.Common;

/// <summary>
/// Содержит вспомогательные методы безопасного ввода из консоли.
/// </summary>
public static class ConsoleHelper
{
    /// <summary>Считывает целое число, повторяя запрос при ошибке.</summary>
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value))
                return value;

            Console.WriteLine("Ошибка: введите целое число.");
        }
    }

    /// <summary>Считывает целое число заданного диапазона.</summary>
    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            int value = ReadInt(prompt);
            if (value >= min && value <= max)
                return value;

            Console.WriteLine($"Введите число от {min} до {max}.");
        }
    }

    /// <summary>Считывает число типа double, повторяя запрос при ошибке.</summary>
    public static double ReadDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
            if (double.TryParse(input, System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture, out double value))
                return value;

            Console.WriteLine("Ошибка: введите корректное число.");
        }
    }

    /// <summary>Считывает непустую строку.</summary>
    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("Строка не должна быть пустой.");
        }
    }
}
