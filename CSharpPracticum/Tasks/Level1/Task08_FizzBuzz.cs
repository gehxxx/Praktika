using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: FizzBuzz 1–100.
/// </summary>
public sealed class Task08_FizzBuzz : ITask
{
    /// <inheritdoc />
    public string Title => "FizzBuzz 1–100";

    /// <inheritdoc />
    public string Description => "Вывести числа от 1 до 100 с заменами Fizz, Buzz и FizzBuzz.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Кратно 3 — Fizz.",
        "Кратно 5 — Buzz.",
        "Кратно 15 — FizzBuzz.",
        "Сначала проверять кратность 15, затем 3 и 5.",

    };

    /// <inheritdoc />
    public void Run()
    {
        for (int number = 1; number <= 100; number++)
        {
            if (number % 15 == 0)
                Console.WriteLine("FizzBuzz");
            else if (number % 3 == 0)
                Console.WriteLine("Fizz");
            else if (number % 5 == 0)
                Console.WriteLine("Buzz");
            else
                Console.WriteLine(number);
        }
    }
}
