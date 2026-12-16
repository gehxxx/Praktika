using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 31: IDisposable и using.</summary>
public sealed class Task31_DisposableFileWriter : TaskBase
{
    /// <inheritdoc />
    public override string Title => "IDisposable и using";
    /// <inheritdoc />
    public override string Description => "Запись в файл с гарантированным закрытием.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        string path=Path.Combine(Path.GetTempPath(),"practicum-filewriter.txt");using(var writer=new FileWriter(path)){writer.WriteLine("Запись через using-блок");}using var writer2=new FileWriter(path);writer2.WriteLine("Запись через using var");Console.WriteLine($"Файл записан: {path}");
    }

    private sealed class FileWriter:IDisposable{private readonly StreamWriter _writer;public FileWriter(string path)=>_writer=new StreamWriter(path,append:false);public void WriteLine(string text)=>_writer.WriteLine(text);public void Dispose()=>_writer.Dispose();}
}
