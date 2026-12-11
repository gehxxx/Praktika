using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task08_FizzBuzz : ITask
{
    public string Title => "FizzBuzz 1–100";

    public string Description => "Заменять числа, кратные 3 и 5, словами Fizz и Buzz.";

    public string[] Requirements =>
    [
        "Для кратных 15 выводить FizzBuzz.",
        "Сначала проверять кратность 15, затем 3 и 5."
    ];

    public void Run()
    {
        for (int number = 1; number <= 100; number++)
        {
            if (number % 15 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (number % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (number % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(number);
            }
        }
    }
}
