using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 48: Git tags v1.0.0.</summary>
public sealed class Task48_GitTagsTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git tags v1.0.0";
    /// <inheritdoc />
    public override string Description => "Аннотированный тег релиза.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Аннотированный тег v1.0.0 создан локально. См. git-notes.md.");
    }
}
