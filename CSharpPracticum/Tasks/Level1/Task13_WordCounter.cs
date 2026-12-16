using CSharpPracticum.Common;
using System.Linq;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Счётчик вхождений слов в тексте (Dictionary).
/// </summary>
public sealed class Task13_WordCounter : ITask
{
    /// <inheritdoc />
    public string Title => "Счётчик вхождений слов в тексте (Dictionary)";

    /// <inheritdoc />
    public string Description => "Посчитать количество вхождений каждого слова в тексте.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Использовать Dictionary<string, int>.",
        "Разбить текст по пробелам и знакам пунктуации.",
        "Привести слова к нижнему регистру.",
        "Вывести пары по убыванию количества.",

    };

    /// <inheritdoc />
    public void Run()
    {
        string text = "C# — отличный язык. Язык C# удобный, а C# популярный!";
        char[] separators = text.Where(char.IsPunctuation).Concat(text.Where(char.IsWhiteSpace)).Distinct().ToArray();
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        Dictionary<string, int> counts = new(StringComparer.OrdinalIgnoreCase);
        foreach (string word in words)
        {
            string normalized = word.ToLowerInvariant();
            if (counts.ContainsKey(normalized))
                counts[normalized]++;
            else
                counts[normalized] = 1;
        }

        foreach (KeyValuePair<string, int> pair in counts.OrderByDescending(pair => pair.Value))
            Console.WriteLine($"{pair.Key} → {pair.Value}");
    }
}
