using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 40: async/await и исключения.</summary>
public sealed class Task40_AsyncDownload : TaskBase, IAsyncTask
{
    /// <inheritdoc />
    public override string Title => "async/await и исключения";
    /// <inheritdoc />
    public override string Description => "Имитация загрузки с задержкой и проверкой URL.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "DownloadAsync возвращает Task<string>.", "Ошибочный URL обрабатывается через try/catch." };
    /// <inheritdoc />
    public override void Run() => RunAsync().GetAwaiter().GetResult();
    /// <inheritdoc />
    public async Task RunAsync()
    {
        try { Console.WriteLine(await DownloadAsync("https://example.com")); }
        catch (Exception exception) { Console.WriteLine(exception.Message); }
        try { Console.WriteLine(await DownloadAsync(" ")); }
        catch (ArgumentException exception) { Console.WriteLine($"Ошибка обработана: {exception.Message}"); }
    }
    private static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("URL не должен быть пустым.", nameof(url));
        await Task.Delay(1000);
        return $"Загрузка {url} завершена (имитация).";
    }
}
