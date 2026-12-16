using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 17: StringBuilder vs конкатенация.</summary>
public sealed class Task17_StringBuilderBenchmark : TaskBase
{
    /// <inheritdoc />
    public override string Title => "StringBuilder vs конкатенация";
    /// <inheritdoc />
    public override string Description => "Сравнение построения строки из 10 000 чисел.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        const int count = 10_000;
        var sw = Stopwatch.StartNew(); string plus = ""; for (int i = 0; i < count; i++) plus += i; sw.Stop(); long plusMs = sw.ElapsedMilliseconds;
        sw.Restart(); var builder = new StringBuilder(); for (int i = 0; i < count; i++) builder.Append(i); string built = builder.ToString(); sw.Stop();
        Console.WriteLine($"Конкатенация +: {plusMs} мс"); Console.WriteLine($"StringBuilder: {sw.ElapsedMilliseconds} мс"); Console.WriteLine($"Разница: {Math.Abs(plusMs-sw.ElapsedMilliseconds)} мс; результаты равны: {plus == built}");
        // StringBuilder изменяет внутренний буфер, избегая создания множества промежуточных неизменяемых строк.
    }
}
