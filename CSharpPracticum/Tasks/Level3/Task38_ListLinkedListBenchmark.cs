using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 38: List vs LinkedList.</summary>
public sealed class Task38_ListLinkedListBenchmark : TaskBase
{
    /// <inheritdoc />
    public override string Title => "List vs LinkedList";
    /// <inheritdoc />
    public override string Description => "Сравнение вставки 1000 элементов в середину коллекций.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        const int size=100_000, inserts=1_000;var list=Enumerable.Range(0,size).ToList();var sw=Stopwatch.StartNew();for(int i=0;i<inserts;i++)list.Insert(list.Count/2,i);sw.Stop();long listMs=sw.ElapsedMilliseconds;var linked=new LinkedList<int>(Enumerable.Range(0,size));sw.Restart();for(int i=0;i<inserts;i++){var node=linked.First!;for(int j=0;j<linked.Count/2;j++)node=node.Next!;linked.AddBefore(node,i);}sw.Stop();Console.WriteLine($"List: {listMs} мс; LinkedList: {sw.ElapsedMilliseconds} мс");Console.WriteLine("LinkedList вставляет быстро при наличии узла, но поиск середины по индексу требует прохода; List сдвигает элементы массива.");
    }
}
