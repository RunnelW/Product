using System;
using System.Text;

public class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string Category { get; set; }

    public Product(string name, decimal price, string category)
    {
        Name = name;
        Price = price;
        Category = category;
    }

    public virtual string GetDisplayInfo()
    {
        return $"Товар: {Name}\nКатегория: {Category}\nЦена: {Price:C}";
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine(GetDisplayInfo());
    }
}

public class DiscountedProduct : Product
{
    public double DiscountPercentage { get; set; }

    public decimal DiscountedPrice
    {
        get
        {
            return Price - (Price * (decimal)(DiscountPercentage / 100));
        }
    }

    public DiscountedProduct(string name, decimal price, string category, double discountPercentage)
        : base(name, price, category)
    {
        if (discountPercentage < 0 || discountPercentage > 100)
        {
            throw new ArgumentException("Скидка должна быть от 0 до 100 процентов");
        }

        DiscountPercentage = discountPercentage;
    }

    public override string GetDisplayInfo()
    {
        return base.GetDisplayInfo() +
               $"\nСкидка: {DiscountPercentage}%" +
               $"\nЦена со скидкой: {DiscountedPrice:C}" +
               $"\nВы экономите: {Price - DiscountedPrice:C}";
    }

    public override void DisplayInfo()
    {
        Console.WriteLine(GetDisplayInfo());
    }

    public void UpdateDiscount(double newDiscountPercentage)
    {
        if (newDiscountPercentage < 0 || newDiscountPercentage > 100)
        {
            throw new ArgumentException("Скидка должна быть от 0 до 100 процентов");
        }

        DiscountPercentage = newDiscountPercentage;
    }

    public string GetDiscountUpdateMessage()
    {
        return $"Скидка на товар '{Name}' обновлена до {DiscountPercentage}%";
    }
}