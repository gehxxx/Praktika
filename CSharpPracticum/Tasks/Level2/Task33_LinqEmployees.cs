using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 33: LINQ: сотрудники.</summary>
public sealed class Task33_LinqEmployees : TaskBase
{
    /// <inheritdoc />
    public override string Title => "LINQ: сотрудники";
    /// <inheritdoc />
    public override string Description => "Топ-3 зарплат, средняя по отделам, фильтр старше 30.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var employees=new List<Employee>{new("Аня",28,90000,"IT"),new("Борис",35,80000,"Sales"),new("Вера",41,120000,"IT"),new("Глеб",25,60000,"HR"),new("Дина",33,110000,"Sales"),new("Егор",39,95000,"IT"),new("Жанна",31,70000,"HR"),new("Илья",45,130000,"IT"),new("Кира",29,85000,"Sales"),new("Лев",36,75000,"HR")};
        Console.WriteLine("Топ-3:");foreach(var e in employees.OrderByDescending(e=>e.Salary).Take(3))Console.WriteLine(e);Console.WriteLine("Средняя по отделам:");foreach(var g in employees.GroupBy(e=>e.Department))Console.WriteLine($"{g.Key}: {g.Average(e=>e.Salary):F0}");Console.WriteLine("Старше 30:");foreach(var e in employees.Where(e=>e.Age>30))Console.WriteLine(e);
    }

    private sealed record Employee(string Name,int Age,decimal Salary,string Department);
}
