using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task13_WordCounter : ITask
{
    public string Title => "Счётчик вхождений слов";

    public string Description => "Разбить текст на слова и вывести частоты по убыванию.";

    public string[] Requirements =>
    [
        "Использовать Dictionary<string, int>.",
        "Игнорировать регистр и разделять по пунктуации.",
        "Сортировать результат по убыванию количества."
    ];

    public void Run()
    {
        Console.WriteLine("Введите текст (пустая строка завершает ввод):");
        string text = Console.ReadLine() ?? string.Empty;

        Dictionary<string, int> counts = new(StringComparer.OrdinalIgnoreCase);

        foreach (Match match in Regex.Matches(text, @"[\p{L}\p{Nd}]+"))
        {
            string word = match.Value.ToLowerInvariant();
            counts[word] = counts.TryGetValue(word, out int count) ? count + 1 : 1;
        }

        if (counts.Count == 0)
        {
            Console.WriteLine("Слова не найдены.");
            return;
        }

        var sortedWords = counts
            .OrderByDescending(pair => pair.Value)
            .ThenBy(pair => pair.Key, StringComparer.Ordinal);

        foreach (KeyValuePair<string, int> entry in sortedWords)
        {
            Console.WriteLine($"{entry.Key} → {entry.Value}");
        }
    }
}
