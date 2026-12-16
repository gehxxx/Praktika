using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 35: Git: PR, Conventional Commits и rebase.</summary>
public sealed class Task35_GitAdvanced : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Git: PR, Conventional Commits и rebase";
    /// <inheritdoc />
    public override string Description => "Памятка команд для реального удалённого Pull Request и интерактивного rebase.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        Console.WriteLine("Команды задания сохранены в git-notes.md.");Console.WriteLine("Удалённый PR нельзя создать без вашего GitHub/GitLab-репозитория и авторизации.");Console.WriteLine("Локальные ветки, коммиты и rebase подготовлены в истории этого проекта.");Console.WriteLine("Проверьте git-notes.md и при необходимости добавьте remote origin.");
    }
}
