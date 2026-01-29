namespace asdfg;

// Интерфейс посетителя с контравариантным параметром
public interface IProductVisitor<in TProduct, out TResult>
    where TProduct : Product
{
    TResult Visit(TProduct product);
}

public class PriceCalculatorVisitor : IProductVisitor<Product, decimal>
{
    public decimal Visit(Product product)
    {
        return product.Price;
    }
}

public class NameGeneratorVisitor : IProductVisitor<Product, string> // ? Свойства Description нет у модели Product
{
    public string Visit(Product product)
    {
        return product.Name;
    }
}



// Реализуйте посетителей:
// 1. PriceCalculatorVisitor (возвращает decimal)
// 2. DescriptionGeneratorVisitor (возвращает string)
// 3. TaxCalculatorVisitor (возвращает TaxInfo)

// Демонстрация двойной вариантности:
// IProductVisitor<Product, decimal> priceVisitor = new PriceCalculatorVisitor();
// IProductVisitor<Smartphone, object> universalVisitor = priceVisitor;
// Оба назначения должны работать
