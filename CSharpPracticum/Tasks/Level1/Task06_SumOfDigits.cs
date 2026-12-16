using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Сумма цифр числа (строка + арифметика).
/// </summary>
public sealed class Task06_SumOfDigits : ITask
{
    /// <inheritdoc />
    public string Title => "Сумма цифр числа (строка + арифметика)";

    /// <inheritdoc />
    public string Description => "Найти сумму цифр введённого числа двумя способами.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Первый способ: преобразовать число в строку и пройти по символам.",
        "Второй способ: использовать while, остаток и целочисленное деление.",
        "Оформить способы отдельными методами.",
        "Для отрицательных чисел брать модуль.",

    };

    /// <inheritdoc />
    public void Run()
    {
        long number = ReadLong("Введите целое число: ");
        Console.WriteLine($"Сумма (через строку): {SumDigitsAsString(number)}");
        Console.WriteLine($"Сумма (арифметически): {SumDigitsArithmetically(number)}");
    }

        private static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (long.TryParse(Console.ReadLine(), out long value))
                    return value;
                Console.WriteLine("Ошибка: введите целое число типа long.");
            }
        }
    
        private static int SumDigitsAsString(long number)
        {
            string digits = Math.Abs((decimal)number).ToString(System.Globalization.CultureInfo.InvariantCulture);
            int sum = 0;
            foreach (char digit in digits)
                sum += int.Parse(digit.ToString());
            return sum;
        }
    
        private static int SumDigitsArithmetically(long number)
        {
            decimal n = Math.Abs((decimal)number);
            int sum = 0;
            while (n > 0)
            {
                sum += (int)(n % 10);
                n /= 10;
            }
            return sum;
        }
}
