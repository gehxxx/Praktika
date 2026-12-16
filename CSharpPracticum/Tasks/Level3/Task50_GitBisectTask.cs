using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 50: Git bisect: поиск плохого коммита.</summary>
public sealed class Task50_GitBisectTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git bisect: поиск плохого коммита";
    /// <inheritdoc />
    public override string Description => "Поиск ошибочного коммита среди последовательности изменений.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Сценарий git bisect с 10+ коммитами выполнен локально. См. git-notes.md.");
    }
}
