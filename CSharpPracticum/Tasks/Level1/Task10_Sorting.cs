using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Сортировка пузырьком + вставками.
/// </summary>
public sealed class Task10_Sorting : ITask
{
    /// <inheritdoc />
    public string Title => "Сортировка пузырьком + вставками";

    /// <inheritdoc />
    public string Description => "Отсортировать массив двумя алгоритмами и сравнить время выполнения.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Реализовать BubbleSort и InsertionSort отдельными методами.",
        "Не использовать LINQ и Array.Sort.",
        "Измерить время через Stopwatch на массиве из 10 000 элементов.",
        "Вывести оба времени и проверить одинаковость результатов.",

    };

    /// <inheritdoc />
    public void Run()
    {
        const int size = 10_000;
        Random random = new();
        int[] source = new int[size];
        for (int i = 0; i < source.Length; i++)
            source[i] = random.Next(0, 100_001);

        int[] bubbleArray = (int[])source.Clone();
        int[] insertionArray = (int[])source.Clone();

        System.Diagnostics.Stopwatch stopwatch = System.Diagnostics.Stopwatch.StartNew();
        BubbleSort(bubbleArray);
        stopwatch.Stop();
        TimeSpan bubbleTime = stopwatch.Elapsed;

        stopwatch.Restart();
        InsertionSort(insertionArray);
        stopwatch.Stop();
        TimeSpan insertionTime = stopwatch.Elapsed;

        Console.WriteLine($"BubbleSort: {bubbleTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"InsertionSort: {insertionTime.TotalMilliseconds:F2} мс");
        Console.WriteLine($"Результаты совпадают: {AreEqual(bubbleArray, insertionArray)}");
    }

        private static void BubbleSort(int[] array)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                bool swapped = false;
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    if (array[j] <= array[j + 1]) continue;
                    (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    swapped = true;
                }
                if (!swapped) break;
            }
        }
    
        private static void InsertionSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int key = array[i];
                int j = i - 1;
                while (j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }
    
        private static bool AreEqual(int[] first, int[] second)
        {
            if (first.Length != second.Length) return false;
            for (int i = 0; i < first.Length; i++)
                if (first[i] != second[i]) return false;
            return true;
        }
}
