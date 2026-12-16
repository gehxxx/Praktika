using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Палиндром (без учёта регистра/пробелов).
/// </summary>
public sealed class Task12_Palindrome : ITask
{
    /// <inheritdoc />
    public string Title => "Палиндром (без учёта регистра/пробелов)";

    /// <inheritdoc />
    public string Description => "Проверить, является ли введённая строка палиндромом.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Игнорировать регистр.",
        "Игнорировать пробелы и знаки пунктуации.",
        "Не использовать LINQ Reverse.",
        "Пустая строка и строка из одного символа считаются палиндромами.",

    };

    /// <inheritdoc />
    public void Run()
    {
        Console.Write("Введите строку: ");
        string value = Console.ReadLine() ?? string.Empty;
        Console.WriteLine(IsPalindrome(value) ? "Это палиндром." : "Это не палиндром.");
    }

        private static bool IsPalindrome(string value)
        {
            string normalized = new string(value
                .Where(char.IsLetterOrDigit)
                .Select(char.ToLowerInvariant)
                .ToArray());
    
            int left = 0;
            int right = normalized.Length - 1;
            while (left < right)
            {
                if (normalized[left] != normalized[right])
                    return false;
                left++;
                right--;
            }
            return true;
        }
}
