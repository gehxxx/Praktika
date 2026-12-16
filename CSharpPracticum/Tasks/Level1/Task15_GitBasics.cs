using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Git: репозиторий → ветка → merge → разрешение конфликта.
/// </summary>
public sealed class Task15_GitBasics : ITask
{
    /// <inheritdoc />
    public string Title => "Git: репозиторий - ветка - merge - разрешение конфликта";

    /// <inheritdoc />
    public string Description => "Пройти базовый сценарий Git: создать репозиторий, коммиты, ветку, merge и разрешить конфликт.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Выполнить git init и сделать 2–3 коммита.",
        "Создать feature/git-basics, изменить файл и закоммитить.",
        "Вернуться в main и выполнить merge.",
        "Создать и вручную разрешить конфликт в README.md.",
        "Сохранить git log --graph --oneline --all в git-notes.md.",

    };

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Выполните команды в терминале в корне отдельной копии проекта.");
        Console.WriteLine("1. Инициализация и первые коммиты:");
        Console.WriteLine("   git init");
        Console.WriteLine("   git branch -M main");
        Console.WriteLine("   git add .");
        Console.WriteLine("   git commit -m \"feat: task 15 - initial project\"");
        Console.WriteLine("   Измените README.md, затем:");
        Console.WriteLine("   git add README.md");
        Console.WriteLine("   git commit -m \"docs: task 15 - update readme\"");
        Console.WriteLine();
        Console.WriteLine("2. Ветка и обычное слияние:");
        Console.WriteLine("   git switch -c feature/git-basics");
        Console.WriteLine("   Измените README.md и сохраните файл.");
        Console.WriteLine("   git add README.md");
        Console.WriteLine("   git commit -m \"feat: task 15 - add feature change\"");
        Console.WriteLine("   git switch main");
        Console.WriteLine("   git merge feature/git-basics");
        Console.WriteLine();
        Console.WriteLine("3. Смоделируйте конфликт:");
        Console.WriteLine("   git switch -c conflict-branch");
        Console.WriteLine("   Измените одну и ту же строку README.md, например на текст из conflict-branch.");
        Console.WriteLine("   git add README.md");
        Console.WriteLine("   git commit -m \"test: task 15 - change readme in conflict branch\"");
        Console.WriteLine("   git switch main");
        Console.WriteLine("   Измените ту же строку README.md другим текстом.");
        Console.WriteLine("   git add README.md");
        Console.WriteLine("   git commit -m \"test: task 15 - change readme in main\"");
        Console.WriteLine("   git merge conflict-branch");
        Console.WriteLine("   Откройте README.md, вручную выберите итоговый текст и удалите маркеры конфликта.");
        Console.WriteLine("   git add README.md");
        Console.WriteLine("   git commit -m \"fix: task 15 - resolve readme merge conflict\"");
        Console.WriteLine();
        Console.WriteLine("4. Сохраните историю:");
        Console.WriteLine("   git log --graph --oneline --all");
        Console.WriteLine("   Скопируйте вывод в git-notes.md.");
        Console.WriteLine();
        Console.WriteLine("Важно: команды Git выполняются вручную в терминале; это задание проверяет реальную историю репозитория.");
    }
}
