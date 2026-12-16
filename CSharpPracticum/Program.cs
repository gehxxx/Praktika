using CSharpPracticum.Menu;

namespace CSharpPracticum;

/// <summary>
/// Точка входа в консольный практикум.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Запускает главное меню приложения.
    /// </summary>
    private static async Task Main()
    {
        await new MenuRunner().RunAsync();
    }
}
