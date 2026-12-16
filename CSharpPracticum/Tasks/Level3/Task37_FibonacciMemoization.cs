using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 37: Мемоизация Фибоначчи.</summary>
public sealed class Task37_FibonacciMemoization : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Мемоизация Фибоначчи";
    /// <inheritdoc />
    public override string Description => "Сравнение рекурсии и Dictionary-кэша.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        const int n=35;var sw=Stopwatch.StartNew();long normal=Fib(n);sw.Stop();long t1=sw.ElapsedMilliseconds;var cache=new Dictionary<int,long>{{0,0},{1,1}};sw.Restart();long memo=FibMemo(n,cache);sw.Stop();Console.WriteLine($"Обычная рекурсия: {normal}, {t1} мс");Console.WriteLine($"Мемоизация: {memo}, {sw.ElapsedMilliseconds} мс");Console.WriteLine($"Результаты совпадают: {normal==memo}");
    }

    private static long Fib(int n)=>n<2?n:Fib(n-1)+Fib(n-2);
    private static long FibMemo(int n,Dictionary<int,long> cache){if(cache.TryGetValue(n,out long v))return v;return cache[n]=FibMemo(n-1,cache)+FibMemo(n-2,cache);}
}
