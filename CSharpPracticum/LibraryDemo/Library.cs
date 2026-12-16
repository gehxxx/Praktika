namespace CSharpPracticum.LibraryDemo;
/// <summary>Книга библиотечного каталога.</summary>
public sealed class Book
{
    /// <summary>Создаёт книгу с названием и автором.</summary>
    public Book(string title, string author) { Title = title; Author = author; }
    /// <summary>Название книги.</summary>
    public string Title { get; }
    /// <summary>Автор книги.</summary>
    public string Author { get; }
    /// <summary>Доступна ли книга для выдачи.</summary>
    public bool IsAvailable { get; internal set; } = true;
}
/// <summary>Читатель и список выданных ему книг.</summary>
public sealed class Reader
{
    /// <summary>Создаёт читателя с именем.</summary>
    public Reader(string name) => Name = name;
    /// <summary>Имя читателя.</summary>
    public string Name { get; }
    /// <summary>Список книг, находящихся у читателя.</summary>
    public List<Book> BorrowedBooks { get; } = new();
}
/// <summary>Операции выдачи и возврата книг с лимитом три книги на читателя.</summary>
public sealed class Library
{
    /// <summary>Выдаёт книгу читателю, если книга доступна и лимит не превышен.</summary>
    public void Borrow(Reader reader, Book book)
    {
        ArgumentNullException.ThrowIfNull(reader); ArgumentNullException.ThrowIfNull(book);
        if (!book.IsAvailable) throw new InvalidOperationException("Книгу уже выдали.");
        if (reader.BorrowedBooks.Count >= 3) throw new InvalidOperationException("Лимит: 3 книги на читателя.");
        book.IsAvailable = false; reader.BorrowedBooks.Add(book);
    }
    /// <summary>Возвращает книгу в библиотеку.</summary>
    public void Return(Reader reader, Book book)
    {
        ArgumentNullException.ThrowIfNull(reader); ArgumentNullException.ThrowIfNull(book);
        if (!reader.BorrowedBooks.Remove(book)) throw new InvalidOperationException("У читателя нет этой книги.");
        book.IsAvailable = true;
    }
}
