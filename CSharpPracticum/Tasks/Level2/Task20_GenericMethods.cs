using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 20: Обобщённые Swap и Max.</summary>
public sealed class Task20_GenericMethods : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Обобщённые Swap и Max";
    /// <inheritdoc />
    public override string Description => "Перестановка и поиск большего значения.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        int x=3,y=8; Swap(ref x,ref y); Console.WriteLine($"int: {x}, {y}; max={Max(x,y)}");
        string a="apple",b="pear"; Swap(ref a,ref b); Console.WriteLine($"string: {a}, {b}; max={Max(a,b)}");
        double c=1.5,d=2.7; Swap(ref c,ref d); Console.WriteLine($"double: {c}, {d}; max={Max(c,d)}");
    }

    private static void Swap<T>(ref T a,ref T b){(a,b)=(b,a);}
    private static T Max<T>(T a,T b) where T:IComparable<T> => a.CompareTo(b)>=0?a:b;
}
