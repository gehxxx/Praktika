using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task05_MultiplicationTable : ITask
{
    public string Title => "Таблица умножения 10×10";

    public string Description => "Вывести все произведения чисел от 1 до 10 в виде ровной таблицы.";

    public string[] Requirements =>
    [
        "Использовать вложенные циклы for.",
        "Выровнять столбцы."
    ];

    public void Run()
    {
        Console.Write("    ");
        for (int column = 1; column <= 10; column++)
        {
            Console.Write($"{column,4}");
        }
        Console.WriteLine();

        for (int row = 1; row <= 10; row++)
        {
            Console.Write($"{row,3} ");
            
            for (int column = 1; column <= 10; column++)
            {
                Console.Write($"{row * column,4}");
            }
            
            Console.WriteLine();
        }
    }
}
