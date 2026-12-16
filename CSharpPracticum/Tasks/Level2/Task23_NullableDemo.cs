using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 23: Nullable-типы, ?? и ?..</summary>
public sealed class Task23_NullableDemo : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Nullable-типы, ?? и ?.";
    /// <inheritdoc />
    public override string Description => "Безопасная работа с отсутствующими значениями.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        int found=FindValue("one")??-1, missing=FindValue("two")??-1; Console.WriteLine($"one={found}, two={missing}");
        Person? person=null; Console.WriteLine(person?.Name??"Имя не задано"); int? check=FindValue("one"); if(check.HasValue) Console.WriteLine(check.Value);
    }

    private readonly Dictionary<string, int> _data = new() { ["one"] = 1 };
    private int? FindValue(string key) => _data.TryGetValue(key, out int value) ? value : null;
    private sealed class Person { public string Name { get; set; }=""; }
}
