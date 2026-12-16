using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Реверс строки без LINQ.
/// </summary>
public sealed class Task07_ReverseString : ITask
{
    /// <inheritdoc />
    public string Title => "Реверс строки без LINQ";

    /// <inheritdoc />
    public string Description => "Перевернуть введённую строку без LINQ и Array.Reverse.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Использовать цикл for от конца к началу.",
        "Корректно обработать пустую строку и строку из одного символа.",

    };

    /// <inheritdoc />
    public void Run()
    {
        Console.Write("Введите строку: ");
        string value = Console.ReadLine() ?? string.Empty;
        Console.WriteLine($"Результат: {Reverse(value)}");
    }

        private static string Reverse(string value)
        {
            string result = string.Empty;
            for (int i = value.Length - 1; i >= 0; i--)
                result += value[i];
            return result;
        }
}
