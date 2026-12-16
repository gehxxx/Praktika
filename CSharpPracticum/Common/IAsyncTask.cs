namespace CSharpPracticum.Common;
/// <summary>Контракт для заданий, содержащих асинхронную работу.</summary>
public interface IAsyncTask
{
    /// <summary>Выполняет задание асинхронно.</summary>
    Task RunAsync();
}
