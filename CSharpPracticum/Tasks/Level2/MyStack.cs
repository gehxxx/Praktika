namespace CSharpPracticum.Tasks.Level2;
/// <summary>Обобщённый стек на массиве с удвоением ёмкости.</summary>
public sealed class MyStack<T>
{
    private T[] _items = new T[4];
    /// <summary>Количество элементов в стеке.</summary>
    public int Count { get; private set; }
    /// <summary>Возвращает true, если стек пуст.</summary>
    public bool IsEmpty => Count == 0;
    /// <summary>Добавляет элемент на вершину.</summary>
    public void Push(T item) { if (Count == _items.Length) Array.Resize(ref _items, _items.Length * 2); _items[Count++] = item; }
    /// <summary>Удаляет и возвращает верхний элемент.</summary>
    public T Pop() { if (IsEmpty) throw new InvalidOperationException("Стек пуст."); T item = _items[--Count]; _items[Count] = default!; return item; }
    /// <summary>Возвращает верхний элемент без удаления.</summary>
    public T Peek() => IsEmpty ? throw new InvalidOperationException("Стек пуст.") : _items[Count - 1];
}
