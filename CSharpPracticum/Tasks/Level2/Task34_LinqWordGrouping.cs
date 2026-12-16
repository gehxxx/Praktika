using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 34: LINQ: группировка слов.</summary>
public sealed class Task34_LinqWordGrouping : TaskBase
{
    /// <inheritdoc />
    public override string Title => "LINQ: группировка слов";
    /// <inheritdoc />
    public override string Description => "Группировка слов по первой букве с сортировкой.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        string[] words={"арбуз","апельсин","банан","берёза","вишня","виноград","груша","дыня","дом","ежевика","ель","инжир"};foreach(var group in words.Where(w=>!string.IsNullOrWhiteSpace(w)).GroupBy(w=>char.ToUpperInvariant(w[0])).OrderBy(g=>g.Key)){Console.WriteLine($"{group.Key}: {string.Join(", ",group.OrderBy(w=>w,StringComparer.CurrentCulture))}");}
    }
}
