namespace asdfg;

public abstract class Notification
{
    public string Recipient { get; set; }
    public string Message { get; set; }
    public abstract void Send();
}

public class EmailNotification : Notification
{
    public string Subject { get; set; }
    public override void Send() => Console.WriteLine($"Sending email: {Subject}");
}

public class SMSNotification : Notification
{
    public string PhoneNumber { get; set; }
    public override void Send() => Console.WriteLine($"Sending SMS to: {PhoneNumber}");
}

// Ковариантный интерфейс для генератора уведомлений
public interface INotificationGenerator<out T> where T : Notification
{
    T GenerateNotification(Order order);
}

public class OrderConfirmationGenerator : INotificationGenerator<EmailNotification> {
    public EmailNotification GenerateNotification(Order order)
    {
        UniversalOrderProcessor orderProcessor = new UniversalOrderProcessor();
        return new EmailNotification(){Message=orderProcessor.Process(order).Message}; 
    }
}
public class ShippingNotificationGenerator : INotificationGenerator<SMSNotification> {
    public SMSNotification GenerateNotification(Order order)
    {
        UniversalOrderProcessor orderProcessor = new UniversalOrderProcessor();
        return new SMSNotification(){Message=orderProcessor.Process(order).Message, PhoneNumber="8 800—555—35———————————————————————————————————————————————————35"}; 
    }
}

// public class PromotionalNotificationGenerator<T> : INotificationGenerator<T> where T : Notification
// {
    // public T GenerateNotification(Order order)
    // {
    //     UniversalOrderProcessor orderProcessor = new UniversalOrderProcessor();
        // return new SMSNotification() { Message = orderProcessor.Process(order).Message };
    // } 
// }

// Реализуйте генераторы:
// 1. OrderConfirmationGenerator (создает EmailNotification)
// 2. ShippingNotificationGenerator (создает SMSNotification)
// 3. PromotionalNotificationGenerator (создает разные типы)

// Ковариантность в действии:
// INotificationGenerator<Notification> generator = new OrderConfirmationGenerator();
// Notification notification = generator.GenerateNotification(order);

