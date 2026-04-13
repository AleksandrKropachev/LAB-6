internal class Program
{
    private static void Main(string[] args)
    {
        
        string name = Product.ReadString("Введите название товара: ");
        double price = Product.ReadPositiveDouble("Введите цену: ");
        double weight = Product.ReadPositiveDouble("Введите вес: ");
        bool available = Product.ReadBool("Есть в наличии? (да/нет): ");

        Product p = new Product(name, price, weight, available);
        Console.WriteLine("\nСозданный продукт:");
        Console.WriteLine(p);

        
        Product copy = new Product(p);
        Console.WriteLine("\nКопия продукта:");
        Console.WriteLine(copy);

       
        p.ToInt();
        Console.WriteLine("\nПосле ToInt:");
        Console.WriteLine(p);

        
        string name2 = Product.ReadString("\nВведите название товара со скидкой: ");
        double price2 = Product.ReadPositiveDouble("Введите цену: ");
        double weight2 = Product.ReadPositiveDouble("Введите вес: ");
        bool available2 = Product.ReadBool("Есть в наличии? (да/нет): ");
        double discount = Product.ReadPositiveDouble("Введите скидку (%): ");

        DiscountProduct dp = new DiscountProduct(name2, price2, weight2, available2, discount);

        Console.WriteLine("\nТовар со скидкой:");
        Console.WriteLine(dp);

        
        Console.WriteLine("Цена со скидкой: " + dp.GetDiscountPrice());

        dp.ChangeDiscount(20);
        Console.WriteLine("\nПосле изменения скидки:");
        Console.WriteLine(dp);
        Console.WriteLine("Цена со скидкой: " + dp.GetDiscountPrice());

        dp.IncreasePrice(15000);
        Console.WriteLine("\nПосле повышения цены:");
        Console.WriteLine(dp);
        Console.WriteLine("Цена со скидкой: " + dp.GetDiscountPrice());
    }
}