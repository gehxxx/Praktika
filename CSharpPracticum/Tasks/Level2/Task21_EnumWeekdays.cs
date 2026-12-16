using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 21: enum дни недели.</summary>
public sealed class Task21_EnumWeekdays : TaskBase
{
    /// <inheritdoc />
    public override string Title => "enum дни недели";
    /// <inheritdoc />
    public override string Description => "Определение выходных и русских названий дней.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        foreach(DayOfWeek day in Enum.GetValues<DayOfWeek>()) Console.WriteLine($"{GetRussianName(day)} — выходной: {IsWeekend(day)}");
    }

    private enum DayOfWeek { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
    private static bool IsWeekend(DayOfWeek d)=>d is DayOfWeek.Saturday or DayOfWeek.Sunday;
    private static string GetRussianName(DayOfWeek d)=>d switch{DayOfWeek.Monday=>"Понедельник",DayOfWeek.Tuesday=>"Вторник",DayOfWeek.Wednesday=>"Среда",DayOfWeek.Thursday=>"Четверг",DayOfWeek.Friday=>"Пятница",DayOfWeek.Saturday=>"Суббота",_=>"Воскресенье"};
}
