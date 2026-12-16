namespace CSharpPracticum.Common;
/// <summary>Базовый класс задания с общим контрактом практикума.</summary>
public abstract class TaskBase : ITask
{
    /// <inheritdoc />
    public abstract string Title { get; }
    /// <inheritdoc />
    public abstract string Description { get; }
    /// <inheritdoc />
    public virtual string[] Requirements => Array.Empty<string>();
    /// <inheritdoc />
    public abstract void Run();
}
