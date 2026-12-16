using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 16: Методы расширения для string.</summary>
public sealed class Task16_StringExtensions : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Методы расширения для string";
    /// <inheritdoc />
    public override string Description => "Extension-методы IsPalindrome, WordCount и ReverseString.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        string[] samples = { "А роза упала на лапу Азора", "hello world", "abc" };
        foreach (string s in samples) Console.WriteLine($"{s} | палиндром: {s.IsPalindrome()}, слов: {s.WordCount()}, наоборот: {s.ReverseString()}");
    }
}

public static class StringExtensions
{
    /// <summary>Проверяет строку на палиндром, игнорируя пробелы и знаки пунктуации.</summary>
    public static bool IsPalindrome(this string value) { string clean = new string(value.Where(char.IsLetterOrDigit).Select(char.ToLowerInvariant).ToArray()); return clean.SequenceEqual(clean.Reverse()); }
    /// <summary>Возвращает количество слов в строке.</summary>
    public static int WordCount(this string value) => value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;
    /// <summary>Возвращает строку в обратном порядке.</summary>
    public static string ReverseString(this string value) { char[] a = value.ToCharArray(); Array.Reverse(a); return new string(a); }
}
