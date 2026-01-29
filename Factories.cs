namespace asdfg;

// Ковариантный интерфейс фабрики
public interface IProductFactory<out T> where T : Product
{
    T CreateProduct(string name, decimal price);
    T CreateProductWithDiscount(string name, decimal price, decimal discount);
}

public class ElectronicsFactory : IProductFactory<Electronics> {
    public Electronics CreateProduct(string name, decimal price)
    {
        return new Electronics(){Name=name, Price=price};
    }

    public Electronics CreateProductWithDiscount(string name, decimal price, decimal discount)
    {
        return new Electronics(){Name=name, Price=price};
    }
}

public class SmartphoneFactory : IProductFactory<Smartphone> {
    public Smartphone CreateProduct(string name, decimal price)
    {
        return new Smartphone(){Name=name, Price=price};
    }

    public Smartphone CreateProductWithDiscount(string name, decimal price, decimal discount)
    {
        return new Smartphone(){Name=name, Price=price};
    }
}

public class LaptopFactory : IProductFactory<Laptop> {
    public Laptop CreateProduct(string name, decimal price)
    {
        return new Laptop(){Name=name, Price=price};
    }

    public Laptop CreateProductWithDiscount(string name, decimal price, decimal discount)
    {
        return new Laptop(){Name=name, Price=price};
    }
}


// Реализуйте фабрики:
// 1. ElectronicsFactory
// 2. SmartphoneFactory
// 3. LaptopFactory

// Использование:
// IProductFactory<Product> factory = new SmartphoneFactory();
// Product smartphone = factory.CreateProduct("iPhone", 999.99m);

