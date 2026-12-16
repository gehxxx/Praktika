namespace CSharpPracticum.Tasks.Level2;
/// <summary>Обобщённая циклическая очередь на массиве с удвоением ёмкости.</summary>
public sealed class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head;
    /// <summary>Количество элементов в очереди.</summary>
    public int Count { get; private set; }
    /// <summary>Возвращает true, если очередь пуста.</summary>
    public bool IsEmpty => Count == 0;
    /// <summary>Добавляет элемент в конец очереди.</summary>
    public void Enqueue(T item)
    {
        if (Count == _items.Length) { var expanded = new T[_items.Length * 2]; for (int i = 0; i < Count; i++) expanded[i] = _items[(_head + i) % _items.Length]; _items = expanded; _head = 0; }
        _items[(_head + Count) % _items.Length] = item; Count++;
    }
    /// <summary>Удаляет и возвращает первый элемент очереди.</summary>
    public T Dequeue() { if (IsEmpty) throw new InvalidOperationException("Очередь пуста."); T item = _items[_head]; _items[_head] = default!; _head = (_head + 1) % _items.Length; Count--; return item; }
    /// <summary>Возвращает первый элемент без удаления.</summary>
    public T Peek() => IsEmpty ? throw new InvalidOperationException("Очередь пуста.") : _items[_head];
}
