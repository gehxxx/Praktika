using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 19: Свой стек и очередь.</summary>
public sealed class Task19_CustomStackQueue : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Свой стек и очередь";
    /// <inheritdoc />
    public override string Description => "Обобщённые стек и очередь на расширяемом массиве.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var stack = new MyStack<int>(); foreach (int x in new[] {1,2,3,4,5}) stack.Push(x); Console.WriteLine($"Stack count={stack.Count}, peek={stack.Peek()}, pop={stack.Pop()}");
        var queue = new MyQueue<int>(); foreach (int x in new[] {1,2,3,4,5}) queue.Enqueue(x); Console.WriteLine($"Queue count={queue.Count}, peek={queue.Peek()}, dequeue={queue.Dequeue()}");
        try { var empty = new MyStack<int>(); empty.Pop(); } catch (InvalidOperationException e) { Console.WriteLine(e.Message); }
    }

}
