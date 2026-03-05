using System;
using System.Text;

class Program
{
    static void Main()
    {
        //Товар
        Product laptop = new Product("Ноутбук", 50000, "Электроника");
        Console.WriteLine("Обычный товар:");
        laptop.DisplayInfo();

        Console.WriteLine("\n" + new string('-', 40) + "\n");

        //Товар со скидкой
        DiscountedProduct phone = new DiscountedProduct("Смартфон", 30000, "Электроника", 15);
        Console.WriteLine("Товар со скидкой:");
        phone.DisplayInfo();

        Console.WriteLine("\n" + new string('-', 40) + "\n");

        //Обновление скидки
        Console.WriteLine("Обновление скидки:");
        phone.UpdateDiscount(25);
        Console.WriteLine(phone.GetDiscountUpdateMessage());
        phone.DisplayInfo();

        // Проверка вычисляемого свойства DiscountedPrice
        Console.WriteLine($"\nПроверка: {phone.DiscountedPrice:C} = {phone.Price:C} - {phone.DiscountPercentage}%");

        Console.ReadKey();
    }
}