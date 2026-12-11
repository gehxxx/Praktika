using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task02_Primitives : ITask
{
    public string Title => "Переменные примитивных типов";

    public string Description => "Объявить переменные разных типов и вывести их значения вместе с именами типов.";

    public string[] Requirements =>
    [
        "Использовать int, long, double, float, decimal, bool, char и string.",
        "Показать GetType().Name.",
        "Для float и decimal указать суффиксы f и m."
    ];

    public void Run()
    {
        int integer = 42;
        long large = 9_000_000_000L;
        double precise = 3.14159;
        float single = 2.5f;
        decimal money = 19.99m;
        bool enabled = true;
        char letter = 'C';
        string text = "C#";

        PrintVariableInfo(nameof(integer), integer);
        PrintVariableInfo(nameof(large), large);
        PrintVariableInfo(nameof(precise), precise);
        PrintVariableInfo(nameof(single), single);
        PrintVariableInfo(nameof(money), money);
        PrintVariableInfo(nameof(enabled), enabled);
        PrintVariableInfo(nameof(letter), letter);
        PrintVariableInfo(nameof(text), text);
    }

    private static void PrintVariableInfo<T>(string name, T value)
    {
        string typeName = value?.GetType().Name ?? typeof(T).Name;
        Console.WriteLine($"{name} = {value} ({typeName})");
    }
}
