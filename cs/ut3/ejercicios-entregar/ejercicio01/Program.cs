using System;

class Program
{
    static void Main()
    {
        double p = 120.0;
        double d = 0.15;
        double i = 0.21;

        double r1 = p * (1 - d);
        double r2 = r1 * (1 + i);

        Console.WriteLine("El precio final es: " + r2);
    }
}