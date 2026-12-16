using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 42: CancellationToken: отмена через 2 секунды.</summary>
public sealed class Task42_CancellationTokenDemo : TaskBase, IAsyncTask
{
    /// <inheritdoc />
    public override string Title => "CancellationToken: отмена через 2 секунды";
    /// <inheritdoc />
    public override string Description => "Асинхронная операция, которую можно отменить.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Цикл содержит 10 задержек по 500 мс.", "Отмена происходит через 2 секунды." };
    /// <inheritdoc />
    public override void Run() => RunAsync().GetAwaiter().GetResult();
    /// <inheritdoc />
    public async Task RunAsync()
    {
        using var cancellation = new CancellationTokenSource();
        Task operation = LongOperationAsync(cancellation.Token);
        await Task.Delay(TimeSpan.FromSeconds(2));
        cancellation.Cancel();
        try { await operation; }
        catch (OperationCanceledException) { Console.WriteLine("Операция отменена."); }
    }
    private static async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 0; i < 10; i++) { await Task.Delay(500, token); Console.WriteLine($"Шаг {i + 1}"); }
    }
}
