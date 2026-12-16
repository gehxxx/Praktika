using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using CSharpPracticum.LibraryDemo;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 45: Мини-проект Библиотека.</summary>
public sealed class Task45_LibraryUnitTests : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Мини-проект Библиотека";
    /// <inheritdoc />
    public override string Description => "Модель библиотеки с лимитом выдачи; пять xUnit-тестов находятся в проекте Tests.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var library=new Library();var reader=new Reader("Анна");var books=Enumerable.Range(1,4).Select(i=>new Book($"Книга {i}","Автор")).ToArray();foreach(var b in books.Take(3))library.Borrow(reader,b);try{library.Borrow(reader,books[3]);}catch(InvalidOperationException e){Console.WriteLine(e.Message);}library.Return(reader,books[0]);Console.WriteLine($"Выдано после возврата: {reader.BorrowedBooks.Count}");Console.WriteLine("Самопроверки: выдача, повторная выдача, лимит, возврат, доступность книги.");
    }

}
