namespace asdfg;

// Этот интерфейс должен поддерживать ковариантность
public interface IReadOnlyRepository<out T> where T : Product
{
    T GetById(string id);
    IEnumerable<T> GetAll();
    IEnumerable<T> FindByPrice(decimal maxPrice);
}

public class ProductRepository : IReadOnlyRepository<Product>
{
    public List<Product> Products = [];
    public IEnumerable<Product> FindByPrice(decimal maxPrice)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Product> GetAll()
    {
        throw new NotImplementedException();
    }

    public Product GetById(string id)
    {
        throw new NotImplementedException();
    }
}


// Реализуйте классы:
// 1. ProductRepository (работает с любыми продуктами)
// 2. ElectronicsRepository (специализируется на электронике)
// 3. SmartphoneRepository (только смартфоны)

// Демонстрация ковариантности:
// IReadOnlyRepository<Product> productRepo = new SmartphoneRepository();
// Должно работать, так как любой смартфон - это продукт
