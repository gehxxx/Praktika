using CSharpPracticum.Common;


namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// Решение задания: Возраст по дате рождения.
/// </summary>
public sealed class Task14_AgeCalculator : ITask
{
    /// <inheritdoc />
    public string Title => "Возраст по дате рождения";

    /// <inheritdoc />
    public string Description => "По дате рождения вычислить возраст в годах, месяцах и днях.";

    /// <inheritdoc />
    public string[] Requirements => new[]
    {
        "Ввести дату через DateTime.TryParse.",
        "Учесть, что день рождения в этом году мог ещё не наступить.",
        "Вывести X лет, Y месяцев, Z дней.",
        "При некорректной или будущей дате вывести ошибку.",

    };

    /// <inheritdoc />
    public void Run()
    {
        Console.Write("Введите дату рождения (например, 15.04.2000): ");
        string input = Console.ReadLine() ?? string.Empty;
        if (!DateTime.TryParse(input, out DateTime birthDate))
        {
            Console.WriteLine("Ошибка: некорректная дата.");
            return;
        }

        DateTime today = DateTime.Today;
        birthDate = birthDate.Date;
        if (birthDate > today)
        {
            Console.WriteLine("Ошибка: дата рождения не может быть в будущем.");
            return;
        }

        int years = today.Year - birthDate.Year;
        DateTime anniversary = birthDate.AddYears(years);
        if (anniversary > today)
        {
            years--;
            anniversary = birthDate.AddYears(years);
        }

        int months = 0;
        while (anniversary.AddMonths(months + 1) <= today)
            months++;

        DateTime afterMonths = anniversary.AddMonths(months);
        int days = (today - afterMonths).Days;
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }
}
