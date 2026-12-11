using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task01_HelloWorld : ITask
{
    public string Title => "Hello, World + текущая дата";

    public string Description => "Вывести приветствие и текущую дату в формате dd.MM.yyyy.";

    public string[] Requirements =>
    [
        "Использовать Console.WriteLine.",
        "Получить дату через DateTime.Now.",
        "Вывести приветствие и дату отдельными строками."
    ];

    public void Run()
    {
        var currentDate = DateTime.Now.ToString("dd.MM.yyyy");
        
        Console.WriteLine("Hello, World!");
        Console.WriteLine(currentDate);
    }
}
