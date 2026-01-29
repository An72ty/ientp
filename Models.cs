namespace asdfg;

public abstract class Product
{
    public string Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
}

public class Electronics : Product
{
    public int WarrantyMonths { get; set; }
}

public class Smartphone : Electronics
{
    public string OS { get; set; }
    public int StorageGB { get; set; }
}

public class Laptop : Electronics
{
    public string Processor { get; set; }
    public int RAM { get; set; }
}

public class Accessory : Product
{
    public string CompatibleWith { get; set; }
}
