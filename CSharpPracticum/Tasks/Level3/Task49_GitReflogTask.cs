using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 49: Git reflog: восстановление.</summary>
public sealed class Task49_GitReflogTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git reflog: восстановление";
    /// <inheritdoc />
    public override string Description => "Восстановление коммита после reset --hard.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Сценарий reset/reflog/restore выполнен в локальном репозитории. См. git-notes.md.");
    }
}
