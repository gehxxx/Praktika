using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 39: yield return: чётные числа.</summary>
public sealed class Task39_YieldEvenNumbers : TaskBase
{
    /// <inheritdoc />
    public override string Title => "yield return: чётные числа";
    /// <inheritdoc />
    public override string Description => "Ленивый генератор чётных чисел без промежуточного списка.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        foreach(int x in GetEvenNumbers(10))Console.WriteLine($"Получено: {x}");
    }

    private static IEnumerable<int> GetEvenNumbers(int max){for(int i=0;i<=max;i+=2){Console.WriteLine($"Генератор подготовил {i}");yield return i;}}
}
