# Open-closed-principle

Принцип відкритості/закритості означає, що класи повинні бути відкриті для розширення, але закриті для модифікації.

Як працює код:
- Є базовий клас Discount з методом Apply.
- StudentDiscount і HolidayDiscount реалізують свої правила знижки.
- У Main створено список знижок і тоді можна застосувати їх.

Якщо потрібно додати нову знижку (наприклад, BirthdayDiscount), то тоді просто треба додати новий клас, не змінюючи існуючі. Це і є суть принципа відкритості/закритості.

## Код
``` csharp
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
```
## Результат
![Результат виконання](scr2.png)
