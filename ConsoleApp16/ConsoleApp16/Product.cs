using System;

internal class Product
{
    protected string name;
    protected double price;
    protected double weight;
    protected bool isAvailable;

    public Product(string name, double price, double weight, bool isAvailable)
    {
        this.name = name;
        this.price = price;
        this.weight = weight;
        this.isAvailable = isAvailable;
    }

    public Product(Product p)
    {
        name = p.name;
        price = p.price;
        weight = p.weight;
        isAvailable = p.isAvailable;
    }

    public void ToInt()
    {
        price = (int)price;
        weight = (int)weight;
    }

    public override string ToString()
    {
        return "Продукт: " + name + " Цена = " + price + ", Вес = " + weight + ", В наличии = " + isAvailable;
    }

    
    public static string ReadString(string message)
    {
        string input;

        Console.Write(message);

        while (string.IsNullOrWhiteSpace(input = Console.ReadLine()))
        {
            Console.WriteLine("Ошибка! Строка не может быть пустой:");
        }

        return input;
    }

   
    public static double ReadPositiveDouble(string message)
    {
        double value;

        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.WriteLine("Ошибка! Введите число больше 0:");
        }

        return value;
    }

    
    public static bool ReadBool(string message)
    {
        Console.Write(message);

        while (true)
        {
            string input = Console.ReadLine().ToLower();

            if (input == "true" || input == "1" || input == "да")
                return true;

            if (input == "false" || input == "0" || input == "нет")
                return false;

            Console.WriteLine("Ошибка! Введите true/false (или да/нет):");
        }
    }
}

class DiscountProduct : Product
{
    private double discount;

    public DiscountProduct(string name, double price, double weight, bool isAvailable, double discount)
        : base(name, price, weight, isAvailable)
    {
        this.discount = discount;
    }

    public DiscountProduct(DiscountProduct p)
        : base(p)
    {
        this.discount = p.discount;
    }

    public double GetDiscountPrice()
    {
        return price - price * discount / 100;
    }

    public void ChangeDiscount(double d)
    {
        discount = d;
    }

    public void IncreasePrice(double value)
    {
        price += value;
    }

    public override string ToString()
    {
        return base.ToString() + ", Скидка = " + discount + "%";
    }
}