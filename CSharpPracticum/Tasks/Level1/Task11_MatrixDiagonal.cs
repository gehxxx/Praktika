using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Диагональ матрицы N×N.
/// </summary>
public sealed class Task11_MatrixDiagonal : ITask
{
    /// <inheritdoc />
    public string Title => "Диагональ матрицы N×N";

    /// <inheritdoc />
    public string Description => "Найти сумму элементов главной диагонали квадратной матрицы.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Размер N вводится пользователем, минимум 2.",
        "Заполнить матрицу случайными числами.",
        "Сумму диагонали посчитать без LINQ в одном цикле for.",
        "Вывести матрицу и сумму.",

    };

    /// <inheritdoc />
    public void Run()
    {
        int size = ConsoleHelper.ReadInt("Введите размер матрицы N (от 2 до 20): ", 2, 20);
        int[,] matrix = new int[size, size];
        Random random = new();
        for (int row = 0; row < size; row++)
            for (int column = 0; column < size; column++)
                matrix[row, column] = random.Next(1, 10);

        Console.WriteLine("Матрица:");
        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
                Console.Write($"{matrix[row, column],4}");
            Console.WriteLine();
        }

        int diagonalSum = 0;
        for (int i = 0; i < size; i++)
            diagonalSum += matrix[i, i];

        Console.WriteLine($"Сумма главной диагонали: {diagonalSum}");
    }
}
