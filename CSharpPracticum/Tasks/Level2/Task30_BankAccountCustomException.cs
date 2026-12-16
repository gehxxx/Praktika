using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 30: BankAccount и своё исключение.</summary>
public sealed class Task30_BankAccountCustomException : TaskBase
{
    /// <inheritdoc />
    public override string Title => "BankAccount и своё исключение";
    /// <inheritdoc />
    public override string Description => "Банковский счёт с проверкой остатка.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        var account=new BankAccount(500m);account.Withdraw(100m);Console.WriteLine($"Остаток: {account.Balance}");try{account.Withdraw(1000m);}catch(InsufficientFundsException e){Console.WriteLine(e.Message);}Console.WriteLine($"Баланс не отрицательный: {account.Balance}");
    }

    private sealed class InsufficientFundsException(string message):Exception(message) { }
    private sealed class BankAccount(decimal balance){private decimal _balance=balance;public decimal Balance=>_balance;public void Deposit(decimal amount){if(amount<=0)throw new ArgumentOutOfRangeException(nameof(amount));_balance+=amount;}public void Withdraw(decimal amount){if(amount<=0)throw new ArgumentOutOfRangeException(nameof(amount));if(amount>_balance)throw new InsufficientFundsException("Недостаточно средств.");_balance-=amount;}}
}
