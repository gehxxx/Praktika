using CSharpPracticum.Common;
namespace CSharpPracticum.Menu;
/// <summary>Меню заданий выбранного уровня.</summary>
public sealed class LevelMenu(string title, IReadOnlyList<ITask> tasks, int firstTaskNumber = 1)
{
    /// <summary>Показывает задания уровня и запускает выбранное.</summary>
    public async Task RunAsync()
    {
        while (true)
        {
            Console.Clear(); Console.WriteLine($"--- {title} ---");
            for (int i = 0; i < tasks.Count; i++) Console.WriteLine($"{i + 1}. Задание {firstTaskNumber + i}: {tasks[i].Title}");
            Console.WriteLine("0. Назад"); Console.Write("Выберите задание: ");
            string choice = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (choice is "0" or "q") return;
            if (!int.TryParse(choice, out int number) || number < 1 || number > tasks.Count) { Console.WriteLine("Неверный номер."); Console.ReadLine(); continue; }
            ITask task = tasks[number - 1]; Console.Clear();
            Console.WriteLine($"Задание {firstTaskNumber + number - 1}: {task.Title}\n{task.Description}\nТребования:");
            foreach (string requirement in task.Requirements) Console.WriteLine("- " + requirement);
            Console.WriteLine("Подсказка: смотрите using, классы и методы в исходном файле задания.\n");
            try { if (task is IAsyncTask asyncTask) await asyncTask.RunAsync(); else task.Run(); } catch (Exception exception) { Console.WriteLine($"Ошибка: {exception.Message}"); }
            Console.WriteLine("\nНажмите Enter для возврата в меню..."); Console.ReadLine();
        }
    }
}
