using System;

namespace Decorator
{
    class Program
    {
        static void Main(string[] args)
        {
            Beverage order1 = new Espresso();
            order1 = new Milk(order1);
            order1 = new Sugar(order1);

            Console.WriteLine("Заказ 1:");
            Console.WriteLine(order1.GetDescription());
            Console.WriteLine(order1.Cost() + " тг");
            Console.WriteLine();

            Beverage order2 = new Tea();
            order2 = new Sugar(order2);
            order2 = new Cinnamon(order2);

            Console.WriteLine("Заказ 2:");
            Console.WriteLine(order2.GetDescription());
            Console.WriteLine(order2.Cost() + " тг");
            Console.WriteLine();

            Beverage order3 = new Latte();
            order3 = new Syrup(order3);
            order3 = new WhippedCream(order3);
            order3 = new Chocolate(order3);

            Console.WriteLine("Заказ 3:");
            Console.WriteLine(order3.GetDescription());
            Console.WriteLine(order3.Cost() + " тг");
            Console.WriteLine();

            Beverage order4 = new Mocha();
            order4 = new Milk(order4);
            order4 = new Syrup(order4);
            order4 = new WhippedCream(order4);
            order4 = new Sugar(order4);

            Console.WriteLine("Заказ 4:");
            Console.WriteLine(order4.GetDescription());
            Console.WriteLine(order4.Cost() + " тг");
        }
    }
}