using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Калькулятор с обработкой деления на ноль.
/// </summary>
public sealed class Task03_Calculator : ITask
{
    /// <inheritdoc />
    public string Title => "Калькулятор с обработкой деления на ноль";

    /// <inheritdoc />
    public string Description => "Принимать два числа и оператор (+, -, *, /), выводить результат.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Обрабатывать оператор через switch.",
        "При делении на ноль вывести сообщение об ошибке.",
        "При неизвестном операторе вывести «Неизвестная операция».",
        "Ввод чисел выполнять через TryParse.",

    };

    /// <inheritdoc />
    public void Run()
    {
        double first = ConsoleHelper.ReadDouble("Введите первое число: ");
        double second = ConsoleHelper.ReadDouble("Введите второе число: ");
        Console.Write("Введите оператор (+, -, *, /): ");
        string operation = (Console.ReadLine() ?? string.Empty).Trim();

        switch (operation)
        {
            case "+":
                Console.WriteLine($"Результат: {first + second}");
                break;
            case "-":
                Console.WriteLine($"Результат: {first - second}");
                break;
            case "*":
                Console.WriteLine($"Результат: {first * second}");
                break;
            case "/":
                if (second == 0)
                    Console.WriteLine("Ошибка: деление на ноль.");
                else
                    Console.WriteLine($"Результат: {first / second}");
                break;
            default:
                Console.WriteLine("Неизвестная операция");
                break;
        }
    }
}
