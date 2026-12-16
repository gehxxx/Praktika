using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 26: Стратегия скидок.</summary>
public sealed class Task26_DiscountStrategy : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Стратегия скидок";
    /// <inheritdoc />
    public override string Description => "Расчёт стоимости через взаимозаменяемые стратегии.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        decimal price=1000m; foreach(IDiscountStrategy strategy in new IDiscountStrategy[]{new NoDiscount(),new VipDiscount(),new PromoDiscount()}){var calc=new PriceCalculator(strategy);Console.WriteLine($"{strategy.GetType().Name}: {calc.Calculate(price):C}");}
    }

    private interface IDiscountStrategy{decimal Apply(decimal price);}
    private sealed class NoDiscount:IDiscountStrategy{public decimal Apply(decimal p)=>p;}
    private sealed class VipDiscount:IDiscountStrategy{public decimal Apply(decimal p)=>p*.90m;}
    private sealed class PromoDiscount:IDiscountStrategy{public decimal Apply(decimal p)=>p*.80m;}
    private sealed class PriceCalculator(IDiscountStrategy strategy){public decimal Calculate(decimal price)=>strategy.Apply(price);}
}
