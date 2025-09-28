using System;
using System.Collections.Generic;

abstract class Discount
{
    public abstract double Apply(double price);
}

class StudentDiscount : Discount
{
    public override double Apply(double price) => price * 0.8;
}

class HolidayDiscount : Discount
{
    public override double Apply(double price) => price * 0.9;
}

class Program
{
    static void Main()
    {
        List<Discount> discounts = new List<Discount>
        {
            new StudentDiscount(),
            new HolidayDiscount()
        };

        double price = 100;
        foreach (var discount in discounts)
        {
            Console.WriteLine($"Price after discount: {discount.Apply(price)}");
        }
    }
}


