using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Таблица умножения 10×10.
/// </summary>
public sealed class Task05_MultiplicationTable : ITask
{
    /// <inheritdoc />
    public string Title => "Таблица умножения 10×10";

    /// <inheritdoc />
    public string Description => "Вывести таблицу умножения размером 10 на 10.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Использовать вложенные циклы for.",
        "Выровнять столбцы.",

    };

    /// <inheritdoc />
    public void Run()
    {
        for (int row = 1; row <= 10; row++)
        {
            for (int column = 1; column <= 10; column++)
                Console.Write($"{row * column,4}");
            Console.WriteLine();
        }
    }
}
