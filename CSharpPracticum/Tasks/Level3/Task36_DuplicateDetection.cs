using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 36: Дубликаты в List.</summary>
public sealed class Task36_DuplicateDetection : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Дубликаты в List";
    /// <inheritdoc />
    public override string Description => "Поиск повторов через HashSet и GroupBy.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var numbers=new List<int>{1,2,3,2,4,5,1,6,3,3};var a=FindWithHashSet(numbers);var b=FindWithGroupBy(numbers);Console.WriteLine($"HashSet: {string.Join(", ",a)}");Console.WriteLine($"GroupBy: {string.Join(", ",b)}");Console.WriteLine($"Наборы равны: {a.SetEquals(b)}");
    }

    private static HashSet<int> FindWithHashSet(IEnumerable<int> xs){var seen=new HashSet<int>();var dup=new HashSet<int>();foreach(int x in xs)if(!seen.Add(x))dup.Add(x);return dup;}
    private static HashSet<int> FindWithGroupBy(IEnumerable<int> xs)=>xs.GroupBy(x=>x).Where(g=>g.Count()>1).Select(g=>g.Key).ToHashSet();
}
