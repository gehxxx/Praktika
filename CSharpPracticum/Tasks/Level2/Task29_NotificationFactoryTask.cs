using System.Diagnostics;
using System.Text;
using System.Text.Json;
using CSharpPracticum.Common;
using System.Linq;
using System.Collections.Generic;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 29: Фабрика уведомлений.</summary>
public sealed class Task29_NotificationFactoryTask : TaskBase
{
    /// <inheritdoc />
    public override string Title => "Фабрика уведомлений";
    /// <inheritdoc />
    public override string Description => "Создание уведомлений по enum через фабрику.";
    /// <inheritdoc />
    public override string[] Requirements => new[] { "Решение оформлено отдельным классом.", "Результат демонстрируется в консольном приложении." };
    /// <inheritdoc />
    public override void Run()
    {
        foreach(NotificationType type in Enum.GetValues<NotificationType>()){INotification n=NotificationFactory.Create(type);n.Send("Тестовое сообщение");}
    }

    private enum NotificationType{Email,Sms,Push}
    private interface INotification{void Send(string message);}
    private sealed class EmailNotification:INotification{public void Send(string m)=>Console.WriteLine($"Email: {m}");}
    private sealed class SmsNotification:INotification{public void Send(string m)=>Console.WriteLine($"SMS: {m}");}
    private sealed class PushNotification:INotification{public void Send(string m)=>Console.WriteLine($"Push: {m}");}
    private static class NotificationFactory{public static INotification Create(NotificationType t)=>t switch{NotificationType.Email=>new EmailNotification(),NotificationType.Sms=>new SmsNotification(),_=>new PushNotification()};}
}
