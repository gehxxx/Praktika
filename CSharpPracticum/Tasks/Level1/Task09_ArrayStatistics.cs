using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task09_ArrayStatistics : ITask
{
    public string Title => "Массивы: min/max/sum/avg";

    public string Description => "Создать массив случайных чисел и найти минимум, максимум, сумму и среднее.";

    public string[] Requirements =>
    [
        "Не использовать LINQ.",
        "Оформить вычисления четырьмя отдельными методами.",
        "Для пустого массива вернуть 0."
    ];

    public void Run()
    {
        int[] numbers = new int[20];
        Random random = new();

        for (int index = 0; index < numbers.Length; index++)
        {
            numbers[index] = random.Next(1, 101);
        }

        Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
        Console.WriteLine($"Минимум: {FindMin(numbers)}");
        Console.WriteLine($"Максимум: {FindMax(numbers)}");
        Console.WriteLine($"Сумма: {CalculateSum(numbers)}");
        Console.WriteLine($"Среднее: {CalculateAverage(numbers):F2}");
    }

    private static int FindMin(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int min = values[0];
        foreach (int value in values)
        {
            if (value < min)
            {
                min = value;
            }
        }

        return min;
    }

    private static int FindMax(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        int max = values[0];
        foreach (int value in values)
        {
            if (value > max)
            {
                max = value;
            }
        }

        return max;
    }

    private static long CalculateSum(int[] values)
    {
        long sum = 0;
        foreach (int value in values)
        {
            sum += value;
        }

        return sum;
    }

    private static double CalculateAverage(int[] values)
    {
        if (values.Length == 0)
        {
            return 0;
        }

        return (double)CalculateSum(values) / values.Length;
    }
}
