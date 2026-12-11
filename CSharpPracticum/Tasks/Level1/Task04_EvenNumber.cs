using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task04_EvenNumber : ITask
{
    public string Title => "Чётность числа (два способа)";

    public string Description => "Определить чётность введённого целого числа двумя отдельными методами.";

    public string[] Requirements =>
    [
        "Первый метод использует остаток от деления на 2.",
        "Второй метод использует тернарный оператор.",
        "Показать результаты обоих методов."
    ];

    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");

        string remainderResult = IsEvenByRemainder(number) ? "чётное" : "нечётное";
        string ternaryResult = IsEvenByTernary(number);

        Console.WriteLine($"Через % 2: {remainderResult}");
        Console.WriteLine($"Тернарным оператором: {ternaryResult}");
    }

    private static bool IsEvenByRemainder(int number)
    {
        return number % 2 == 0;
    }

    private static string IsEvenByTernary(int number)
    {
        return number % 2 == 0 ? "чётное" : "нечётное";
    }
}
