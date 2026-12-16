namespace CSharpPracticum.Common;
/// <summary>Контракт консольного задания практикума.</summary>
public interface ITask { string Title { get; } string Description { get; } string[] Requirements { get; } void Run(); }
