using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Hello, World + текущая дата.
/// </summary>
public sealed class Task01_HelloWorld : ITask
{
    /// <inheritdoc />
    public string Title => "Hello, World + текущая дата";

    /// <inheritdoc />
    public string Description => "Вывести приветствие и текущую дату.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Использовать Console.WriteLine.",
        "Получить дату через DateTime.Now и отформатировать как dd.MM.yyyy.",
        "Вывести две строки: приветствие и дату.",

    };

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    }
}
