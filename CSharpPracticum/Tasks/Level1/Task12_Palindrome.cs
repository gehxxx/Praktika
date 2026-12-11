using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task12_Palindrome : ITask
{
    public string Title => "Палиндром";

    public string Description => "Проверить, читается ли строка одинаково слева направо и справа налево.";

    public string[] Requirements =>
    [
        "Игнорировать регистр, пробелы и знаки пунктуации.",
        "Не использовать LINQ Reverse.",
        "Пустая строка считается палиндромом."
    ];

    public void Run()
    {
        Console.Write("Введите строку: ");
        string input = Console.ReadLine() ?? string.Empty;

        string message = IsPalindrome(input) ? "Это палиндром." : "Это не палиндром.";
        Console.WriteLine(message);
    }

    private static bool IsPalindrome(string input)
    {
        StringBuilder normalized = new();

        foreach (char character in input.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(character))
            {
                normalized.Append(character);
            }
        }

        int left = 0;
        int right = normalized.Length - 1;

        while (left < right)
        {
            if (normalized[left] != normalized[right])
            {
                return false;
            }

            left++;
            right--;
        }

        return true;
    }
}
