using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 43: Порядок catch и finally.</summary>
public sealed class Task43_ExceptionOrder : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Порядок catch и finally";
    /// <inheritdoc />
    public override string Description => "Обработка нескольких типов исключений.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        foreach(string mode in new[]{"format","divide","custom"}){try{ThrowFor(mode);}catch(FormatException){Console.WriteLine("FormatException обработан");}catch(DivideByZeroException){Console.WriteLine("DivideByZeroException обработан");}catch(CustomException){Console.WriteLine("CustomException обработан");}catch(Exception){Console.WriteLine("Общая ошибка");}finally{Console.WriteLine("завершено");}}
    }

    private sealed class CustomException:Exception { }
    private static void ThrowFor(string mode){switch(mode){case "format":throw new FormatException();case "divide":_ = 1/int.Parse("0");break;default:throw new CustomException();}}
}
