using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task03_Calculator : ITask
{
    public string Title => "Калькулятор с обработкой деления на ноль";

    public string Description => "Принимает два числа и оператор (+, -, *, /), затем выводит результат.";

    public string[] Requirements =>
    [
        "Обрабатывать оператор через switch.",
        "Не падать при делении на ноль.",
        "Сообщать о неизвестной операции.",
        "Проверять ввод чисел."
    ];

    public void Run()
    {
        double left = ConsoleHelper.ReadDouble("Первое число: ");
        
        Console.Write("Операция (+, -, *, /): ");
        string op = (Console.ReadLine() ?? string.Empty).Trim();
        
        double right = ConsoleHelper.ReadDouble("Второе число: ");

        string output = op switch
        {
            "+" => $"Результат: {left + right}",
            "-" => $"Результат: {left - right}",
            "*" => $"Результат: {left * right}",
            "/" when right == 0 => "Ошибка: деление на ноль.",
            "/" => $"Результат: {left / right}",
            _ => "Неизвестная операция"
        };

        Console.WriteLine(output);
    }
}
