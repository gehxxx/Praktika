using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 22: params и перегрузка.</summary>
public sealed class Task22_ParamsSum : TaskBase
{
    /// <inheritdoc />
    public override string Title => "params и перегрузка";
    /// <inheritdoc />
    public override string Description => "Сумма произвольного числа аргументов или массива.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine(Sum(1,2,3)); Console.WriteLine(Sum(new[]{1,2,3})); Console.WriteLine(Sum());
    }

    // В C# params int[] и int[] имеют одинаковую CLR-сигнатуру, поэтому отдельную перегрузку объявить нельзя.
    // Один метод params принимает и Sum(1, 2, 3), и Sum(new[] { 1, 2, 3 }), и Sum().
    private static int Sum(params int[] numbers)=>numbers.Sum();
}
