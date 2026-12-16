using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 27: IComparable и IComparer<Student>.</summary>
public sealed class Task27_StudentComparers : TaskBase
{
    /// <inheritdoc />
    public override string Title => "IComparable и IComparer<Student>";
    /// <inheritdoc />
    public override string Description => "Сортировка студентов по баллу и имени.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var students=new List<Student>{new("Иван",4.5),new("Анна",4.9),new("Пётр",3.8),new("Мария",4.7)};students.Sort();Console.WriteLine("По баллу:");students.ForEach(Console.WriteLine);students.Sort(new ByNameComparer());Console.WriteLine("По имени:");students.ForEach(Console.WriteLine);
    }

    private sealed class Student(string name,double grade):IComparable<Student>{public string Name{get;}=name;public double AverageGrade{get;}=grade;public int CompareTo(Student? other)=>other is null?1:other.AverageGrade.CompareTo(AverageGrade);public override string ToString()=>$"{Name}: {AverageGrade:F1}";}
    private sealed class ByNameComparer:IComparer<Student>{public int Compare(Student? x,Student? y)=>StringComparer.CurrentCulture.Compare(x?.Name,y?.Name);}
}
