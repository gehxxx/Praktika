using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Чётность числа (два способа).
/// </summary>
public sealed class Task04_EvenNumber : ITask
{
    /// <inheritdoc />
    public string Title => "Чётность числа (два способа)";

    /// <inheritdoc />
    public string Description => "Определить, является ли введённое число чётным двумя способами.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Первый способ: % 2 == 0.",
        "Второй способ: тернарный оператор ? :.",
        "Оформить оба способа отдельными методами.",
        "Вывести оба результата.",

    };

    /// <inheritdoc />
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Через % 2: {(IsEvenWithRemainder(number) ? "чётное" : "нечётное")}");
        Console.WriteLine($"Через тернарный оператор: {GetEvenText(number)}");
    }

        private static bool IsEvenWithRemainder(int number)
        {
            return number % 2 == 0;
        }
    
        private static string GetEvenText(int number)
        {
            return number % 2 == 0 ? "чётное" : "нечётное";
        }
}
