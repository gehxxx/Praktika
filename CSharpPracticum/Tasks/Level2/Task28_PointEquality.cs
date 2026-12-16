using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 28: Equals и GetHashCode для Point.</summary>
public sealed class Task28_PointEquality : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Equals и GetHashCode для Point";
    /// <inheritdoc />
    public override string Description => "Равенство точек и уникальность в HashSet.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var p1=new Point(2,3);var p2=new Point(2,3);var p3=new Point(4,5);Console.WriteLine($"p1 == p2 по Equals: {p1.Equals(p2)}");var set=new HashSet<Point>{p1,p2,p3};Console.WriteLine($"HashSet count={set.Count}");
    }

    private sealed class Point(int x,int y):IEquatable<Point>{public int X{get;}=x;public int Y{get;}=y;public bool Equals(Point? other)=>other is not null&&X==other.X&&Y==other.Y;public override bool Equals(object? obj)=>obj is Point p&&Equals(p);public override int GetHashCode()=>HashCode.Combine(X,Y); }
}
