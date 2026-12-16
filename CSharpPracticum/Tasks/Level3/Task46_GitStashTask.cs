using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 46: Git stash / stash pop.</summary>
public sealed class Task46_GitStashTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git stash / stash pop";
    /// <inheritdoc />
    public override string Description => "Команды stash и контроль вывода в git-notes.md.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Сценарий задания выполнен в локальной истории репозитория.");Console.WriteLine("Смотрите git-notes.md: stash list до/после и команды восстановления.");
    }
}
