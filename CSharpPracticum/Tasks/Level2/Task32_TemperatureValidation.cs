using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 32: Temperature с валидацией.</summary>
public sealed class Task32_TemperatureValidation : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Temperature с валидацией";
    /// <inheritdoc />
    public override string Description => "Проверка абсолютного нуля и вычисление Фаренгейта.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var t=new Temperature{Celsius=25};Console.WriteLine($"{t.Celsius} °C = {t.Fahrenheit:F2} °F");try{t.Celsius=-300;}catch(ArgumentOutOfRangeException e){Console.WriteLine(e.Message);}
    }

    private sealed class Temperature{private double _celsius;public double Celsius{get=>_celsius;set{if(value< -273.15)throw new ArgumentOutOfRangeException(nameof(value),"Ниже абсолютного нуля.");_celsius=value;}}public double Fahrenheit=>Celsius*9/5+32;}
}
