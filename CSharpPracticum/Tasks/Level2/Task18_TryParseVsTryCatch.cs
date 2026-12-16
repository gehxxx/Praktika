using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 18: TryParse vs try/catch.</summary>
public sealed class Task18_TryParseVsTryCatch : TaskBase
{
    /// <inheritdoc />
    public override string Title => "TryParse vs try/catch";
    /// <inheritdoc />
    public override string Description => "Два безопасных способа преобразования строки в int.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        foreach (string s in new[] { "123", "abc" }) { bool ok = ParseTry(s, out int a); int? b = ParseCatch(s); Console.WriteLine($"{s}: TryParse={ok}, значение={a}; Parse={b?.ToString() ?? "ошибка"}"); }
    }

    private static bool ParseTry(string text, out int value) => int.TryParse(text, out value);
    private static int? ParseCatch(string text) { try { return int.Parse(text); } catch (FormatException) { return null; } }
}
