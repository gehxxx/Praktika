using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Массивы: min/max/sum/avg.
/// </summary>
public sealed class Task09_ArrayStatistics : ITask
{
    /// <inheritdoc />
    public string Title => "Массивы: min/max/sum/avg";

    /// <inheritdoc />
    public string Description => "Для массива чисел найти минимум, максимум, сумму и среднее без LINQ.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Заполнить массив случайными числами 1–100, размер 20.",
        "Не использовать LINQ Min/Max/Sum/Average.",
        "Оформить четыре операции отдельными методами.",
        "Обработать пустой массив.",

    };

    /// <inheritdoc />
    public void Run()
    {
        int[] numbers = new int[20];
        Random random = new();
        for (int i = 0; i < numbers.Length; i++)
            numbers[i] = random.Next(1, 101);

        Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
        if (numbers.Length == 0)
        {
            Console.WriteLine("Массив пуст.");
            return;
        }

        Console.WriteLine($"Минимум: {FindMin(numbers)}");
        Console.WriteLine($"Максимум: {FindMax(numbers)}");
        Console.WriteLine($"Сумма: {CalculateSum(numbers)}");
        Console.WriteLine($"Среднее: {CalculateAverage(numbers):F2}");
    }

        private static int FindMin(int[] numbers)
        {
            if (numbers.Length == 0) throw new ArgumentException("Массив пуст.");
            int min = numbers[0];
            foreach (int number in numbers)
                if (number < min) min = number;
            return min;
        }
    
        private static int FindMax(int[] numbers)
        {
            if (numbers.Length == 0) throw new ArgumentException("Массив пуст.");
            int max = numbers[0];
            foreach (int number in numbers)
                if (number > max) max = number;
            return max;
        }
    
        private static long CalculateSum(int[] numbers)
        {
            long sum = 0;
            foreach (int number in numbers) sum += number;
            return sum;
        }
    
        private static double CalculateAverage(int[] numbers)
        {
            if (numbers.Length == 0) throw new ArgumentException("Массив пуст.");
            return (double)CalculateSum(numbers) / numbers.Length;
        }
}
