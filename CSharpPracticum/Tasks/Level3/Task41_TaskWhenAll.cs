using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 41: Task.WhenAll: 10 задач.</summary>
public sealed class Task41_TaskWhenAll : TaskBase, IAsyncTask
{
    /// <inheritdoc />
    public override string Title => "Task.WhenAll: 10 задач";
    /// <inheritdoc />
    public override string Description => "Сравнение последовательного и параллельного запуска.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Последовательный запуск использует await.", "Параллельный запуск использует Task.WhenAll." };
    /// <inheritdoc />
    public override void Run() => RunAsync().GetAwaiter().GetResult();
    /// <inheritdoc />
    public async Task RunAsync()
    {
        var stopwatch = Stopwatch.StartNew();
        var sequential = new List<int>();
        for (int i = 1; i <= 10; i++) sequential.Add(await WorkAsync(i));
        stopwatch.Stop(); long sequentialTime = stopwatch.ElapsedMilliseconds;
        stopwatch.Restart();
        int[] parallel = await Task.WhenAll(Enumerable.Range(1, 10).Select(WorkAsync));
        stopwatch.Stop();
        Console.WriteLine($"Последовательно: {sequentialTime} мс; параллельно: {stopwatch.ElapsedMilliseconds} мс");
        Console.WriteLine($"Результаты одинаковые: {sequential.SequenceEqual(parallel)}");
    }
    private static async Task<int> WorkAsync(int id) { await Task.Delay(500); return id; }
}
