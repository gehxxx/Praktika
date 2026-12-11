using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;

namespace CSharpPracticum.Menu;

public sealed class MenuRunner
{
    private readonly IReadOnlyList<ITask> _level1 =
    [
        new Task01_HelloWorld(),
        new Task02_Primitives(),
        new Task03_Calculator(),
        new Task04_EvenNumber(),
        new Task05_MultiplicationTable(),
        new Task06_DigitSum(),
        new Task07_ReverseString(),
        new Task08_FizzBuzz(),
        new Task09_ArrayStatistics(),
        new Task10_Sorting(),
        new Task11_MatrixDiagonal(),
        new Task12_Palindrome(),
        new Task13_WordCounter(),
        new Task14_AgeCalculator()
    ];

    public void Run()
    {
        while (true)
        {
            ClearScreen();
            PrintMainMenu();

            Console.Write("\n> Выберите пункт: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            switch (choice)
            {
                case "1":
                    RunLevel1();
                    break;

                case "2":
                case "3":
                    Console.WriteLine("\n[!] Задания этого уровня пока находятся в разработке.");
                    Pause();
                    break;

                case "4":
                case "0":
                case "q":
                    return;

                default:
                    Console.WriteLine("\n[!] Неизвестный пункт меню. Попробуйте ещё раз.");
                    Pause();
                    break;
            }
        }
    }

    private void RunLevel1()
    {
        while (true)
        {
            ClearScreen();
            PrintLevel1Menu();

            Console.Write("\n> Введите номер задания: ");
            string choice = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();

            if (choice is "0" or "q")
            {
                return;
            }

            if (!int.TryParse(choice, out int number) || number < 1 || number > _level1.Count)
            {
                Console.WriteLine($"\n[!] Укажите число от 1 до {_level1.Count} или 0 для возврата.");
                Pause();
                continue;
            }

            ExecuteTask(number, _level1[number - 1]);
        }
    }

    private static void ExecuteTask(int number, ITask task)
    {
        ClearScreen();
        PrintTaskHeader(number, task);

        try
        {
            task.Run();
        }
        catch (Exception exception)
        {
            Console.WriteLine($"\n[Ошибка выполнения] {exception.Message}");
        }

        Pause();
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine("╔══════════════════════════════════════════════════════╗");
        Console.WriteLine("║                    ПРАКТИКУМ ПО C#                   ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════╣");
        Console.WriteLine("║  [1] Уровень 1 — Базовый (задания 1–15)              ║");
        Console.WriteLine("║  [2] Уровень 2 — Средний (в разработке)              ║");
        Console.WriteLine("║  [3] Уровень 3 — Продвинутый (в разработке)          ║");
        Console.WriteLine("╟──────────────────────────────────────────────────────╢");
        Console.WriteLine("║  [0] Выход из программы                              ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════╝");
    }

    private void PrintLevel1Menu()
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────┐");
        Console.WriteLine("│                 УРОВЕНЬ 1: БАЗОВЫЙ                   │");
        Console.WriteLine("└──────────────────────────────────────────────────────┘");

        for (int index = 0; index < _level1.Count; index++)
        {
            Console.WriteLine($"  [{index + 1,2}] {_level1[index].Title}");
        }

        Console.WriteLine("────────────────────────────────────────────────────────");
        Console.WriteLine("  [ 0] Назад в главное меню");
    }

    private static void PrintTaskHeader(int number, ITask task)
    {
        Console.WriteLine("┌──────────────────────────────────────────────────────┐");
        Console.WriteLine($"│ ЗАДАНИЕ #{number:D2}: {task.Title}");
        Console.WriteLine("└──────────────────────────────────────────────────────┘");
        Console.WriteLine($"Описание: {task.Description}");
        Console.WriteLine("\nТребования:");

        foreach (string requirement in task.Requirements)
        {
            Console.WriteLine($"  • {requirement}");
        }

        Console.WriteLine("────────────────────────────────────────────────────────\n");
    }

    private static void ClearScreen()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }
    }

    private static void Pause()
    {
        Console.WriteLine("\n────────────────────────────────────────────────────────");
        Console.Write("Нажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }
}
