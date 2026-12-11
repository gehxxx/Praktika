using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task07_ReverseString : ITask
{
    public string Title => "Реверс строки без LINQ";

    public string Description => "Перевернуть введённую строку циклом от последнего символа к первому.";

    public string[] Requirements =>
    [
        "Не использовать Array.Reverse и LINQ.",
        "Корректно обработать пустую строку и строку из одного символа."
    ];

    public void Run()
    {
        Console.Write("Введите строку: ");
        string value = Console.ReadLine() ?? string.Empty;

        string reversed = Reverse(value);
        Console.WriteLine($"Результат: {reversed}");
    }

    private static string Reverse(string value)
    {
        char[] result = new char[value.Length];
        int target = 0;

        for (int source = value.Length - 1; source >= 0; source--)
        {
            result[target] = value[source];
            target++;
        }

        return new string(result);
    }
}
