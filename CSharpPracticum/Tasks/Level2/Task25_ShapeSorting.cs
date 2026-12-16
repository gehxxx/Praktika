using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 25: IShape и сортировка фигур.</summary>
public sealed class Task25_ShapeSorting : TaskBase
{
    /// <inheritdoc />
    public override string Title => "IShape и сортировка фигур";
    /// <inheritdoc />
    public override string Description => "Расчёт площадей и сортировка фигур по возрастанию.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        List<IShape> shapes=new(){new Circle(2),new Rectangle(2,3),new Triangle(3,4,5),new Circle(1),new Rectangle(4,5)};
        Console.WriteLine("До сортировки:");foreach(var s in shapes)Console.WriteLine($"{s}: S={s.Area():F2}, P={s.Perimeter():F2}");
        shapes.Sort((a,b)=>a.Area().CompareTo(b.Area()));Console.WriteLine("После сортировки:");foreach(var s in shapes)Console.WriteLine($"{s}: S={s.Area():F2}");
    }

    private interface IShape{double Area();double Perimeter();}
    private sealed class Circle(double r):IShape{public double Area()=>Math.PI*r*r;public double Perimeter()=>2*Math.PI*r;public override string ToString()=>"Круг";}
    private sealed class Rectangle(double w,double h):IShape{public double Area()=>w*h;public double Perimeter()=>2*(w+h);public override string ToString()=>"Прямоугольник";}
    private sealed class Triangle(double a,double b,double c):IShape{public double Area(){double p=(a+b+c)/2;return Math.Sqrt(p*(p-a)*(p-b)*(p-c));}public double Perimeter()=>a+b+c;public override string ToString()=>"Треугольник";}
}
