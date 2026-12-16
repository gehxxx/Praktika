using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 47: Git rebase -i: squash.</summary>
public sealed class Task47_GitRebaseTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git rebase -i: squash";
    /// <inheritdoc />
    public override string Description => "Объединение четырёх коммитов в один.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Ветка feature/squash-demo и интерактивное объединение 4 коммитов отражены в git-notes.md.");
    }
}
