using CSharpPracticum.Common;
using CSharpPracticum.Tasks.Level1;
using CSharpPracticum.Tasks.Level2;
using CSharpPracticum.Tasks.Level3;
namespace CSharpPracticum.Menu;
/// <summary>Управляет главным меню практикума.</summary>
public sealed class MenuRunner
{
    private readonly LevelMenu _levelOne = new("Уровень 1 — Базовый", new ITask[] {
        new Task01_HelloWorld(),
        new Task02_Primitives(),
        new Task03_Calculator(),
        new Task04_EvenNumber(),
        new Task05_MultiplicationTable(),
        new Task06_SumOfDigits(),
        new Task07_ReverseString(),
        new Task08_FizzBuzz(),
        new Task09_ArrayStatistics(),
        new Task10_Sorting(),
        new Task11_MatrixDiagonal(),
        new Task12_Palindrome(),
        new Task13_WordCounter(),
        new Task14_AgeCalculator(),
        new Task15_GitBasics()});
    private readonly LevelMenu _levelTwo = new("Уровень 2 — Средний", new ITask[] {
        new Task16_StringExtensions(),
        new Task17_StringBuilderBenchmark(),
        new Task18_TryParseVsTryCatch(),
        new Task19_CustomStackQueue(),
        new Task20_GenericMethods(),
        new Task21_EnumWeekdays(),
        new Task22_ParamsSum(),
        new Task23_NullableDemo(),
        new Task24_AnimalPolymorphism(),
        new Task25_ShapeSorting(),
        new Task26_DiscountStrategy(),
        new Task27_StudentComparers(),
        new Task28_PointEquality(),
        new Task29_NotificationFactoryTask(),
        new Task30_BankAccountCustomException(),
        new Task31_DisposableFileWriter(),
        new Task32_TemperatureValidation(),
        new Task33_LinqEmployees(),
        new Task34_LinqWordGrouping(),
        new Task35_GitAdvanced()}, 16);
    private readonly LevelMenu _levelThree = new("Уровень 3 — Продвинутый", new ITask[] {
        new Task36_DuplicateDetection(),
        new Task37_FibonacciMemoization(),
        new Task38_ListLinkedListBenchmark(),
        new Task39_YieldEvenNumbers(),
        new Task40_AsyncDownload(),
        new Task41_TaskWhenAll(),
        new Task42_CancellationTokenDemo(),
        new Task43_ExceptionOrder(),
        new Task44_TodoJson(),
        new Task45_LibraryUnitTests(),
        new Task46_GitStashTask(),
        new Task47_GitRebaseTask(),
        new Task48_GitTagsTask(),
        new Task49_GitReflogTask(),
        new Task50_GitBisectTask()}, 36);
    /// <summary>Запускает главное меню до выбора выхода.</summary>
    public async Task RunAsync()
    {
        while(true){Console.Clear();Console.WriteLine("=== Практикум по C# ===");Console.WriteLine("1. Уровень 1 (1–15)");Console.WriteLine("2. Уровень 2 (16–35)");Console.WriteLine("3. Уровень 3 (36–50)");Console.WriteLine("4. Выход");Console.Write("Выберите: ");string c=(Console.ReadLine()??"").Trim().ToLowerInvariant();switch(c){case "1":await _levelOne.RunAsync();break;case "2":await _levelTwo.RunAsync();break;case "3":await _levelThree.RunAsync();break;case "4":case "0":case "q":return;default:Console.WriteLine("Неверный пункт.");Console.ReadLine();break;}}
    }
}
