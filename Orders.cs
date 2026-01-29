namespace asdfg;

public abstract class Order
{
    public string OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public abstract decimal CalculateTotal();
}

public class StandardOrder : Order
{
    public List<Product> Items { get; set; }
    public override decimal CalculateTotal() => Items.Sum(p => p.Price);
}

public class DiscountedOrder : StandardOrder
{
    public decimal DiscountPercentage { get; set; }
    public override decimal CalculateTotal() 
        => base.CalculateTotal() * (1 - DiscountPercentage / 100);
}

public class ExpressOrder : Order
{
    public Product Item { get; set; }
    public decimal ExpressFee { get; set; }
    public override decimal CalculateTotal() => Item.Price + ExpressFee;
}

// Контравариантный интерфейс обработчика заказов
public interface IOrderProcessor<in T> where T : Order
{
    ProcessingResult Process(T order);
    bool Validate(T order);
}

public class StandardOrderProcessor : IOrderProcessor<StandardOrder>
{
    public ProcessingResult Process(StandardOrder order)
    {
         if (Validate(order))
        {
            return new ProcessingResult(){Success=true, Message=$"Success! Order id: {order.OrderId}"};
        }
        return new ProcessingResult(){Success=false, Message=$"Failed. Order id: {order.OrderId}"};
    }

    public bool Validate(StandardOrder order)
    {
        return true; // todo: юзефул валидатор
    }
}

public class DiscountedOrderProcessor : IOrderProcessor<DiscountedOrder>
{
    public ProcessingResult Process(DiscountedOrder order)
    {
         if (Validate(order))
        {
            return new ProcessingResult(){Success=true, Message=$"Success! Order id: {order.OrderId}"};
        }
        return new ProcessingResult(){Success=false, Message=$"Failed. Order id: {order.OrderId}"};
    }

    public bool Validate(DiscountedOrder order)
    {
        return true; // todo: юзефул валидатор x2
    }
}

public class UniversalOrderProcessor : IOrderProcessor<Order>
{
    public ProcessingResult Process(Order order)
    {
         if (Validate(order))
        {
            return new ProcessingResult(){Success=true, Message=$"Success! Order id: {order.OrderId}"};
        }
        return new ProcessingResult(){Success=false, Message=$"Failed. Order id: {order.OrderId}"};
    }

    public bool Validate(Order order)
    {
        return true; // todo: юзефул валидатор x3
    }
}

public class ProcessingResult
{
    public bool Success { get; set; }
    public string Message { get; set; }
}

// Реализуйте:
// 1. StandardOrderProcessor (обрабатывает стандартные заказы)
// 2. DiscountedOrderProcessor (обрабатывает заказы со скидкой)
// 3. UniversalOrderProcessor (обрабатывает любые заказы)

// Демонстрация контравариантности:
// IOrderProcessor<DiscountedOrder> discountProcessor = new UniversalOrderProcessor();
// Должно работать, так как UniversalOrderProcessor может обработать
// любой заказ, включая DiscountedOrder



