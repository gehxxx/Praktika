using CSharpPracticum.Common;
using System.Globalization;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Переменные примитивных типов.
/// </summary>
public sealed class Task02_Primitives : ITask
{
    /// <inheritdoc />
    public string Title => "Переменные примитивных типов";

    /// <inheritdoc />
    public string Description => "Объявить переменные примитивных типов и вывести их значения и типы.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Объявить int, long, double, float, decimal, bool, char, string.",
        "Для каждой переменной вывести значение и GetType().Name.",
        "Для decimal использовать суффикс m, для float — f."
    };

    /// <inheritdoc />
    public void Run()
    {
        int integer = 10;
        long longInteger = 100000L;
        double doubleNumber = 12.5;
        float floatNumber = 3.14f;
        decimal decimalNumber = 99.99m;
        bool boolean = true;
        char character = 'A';
        string text = "C#";

        PrintVariable(nameof(integer), integer);
        PrintVariable(nameof(longInteger), longInteger);
        PrintVariable(nameof(doubleNumber), doubleNumber);
        PrintVariable(nameof(floatNumber), floatNumber);
        PrintVariable(nameof(decimalNumber), decimalNumber);
        PrintVariable(nameof(boolean), boolean);
        PrintVariable(nameof(character), character);
        PrintVariable(nameof(text), text);
    }

    private static void PrintVariable<T>(string name, T value)
    {
        Console.WriteLine($"{name} = {Convert.ToString(value, CultureInfo.InvariantCulture)} ({value?.GetType().Name})");
    }
}
