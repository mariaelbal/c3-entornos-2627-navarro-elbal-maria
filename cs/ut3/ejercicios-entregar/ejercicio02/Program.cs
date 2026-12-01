using System;

class Program
{
    static void Main()
    {
        double sub1 = 80.0;
        Console.WriteLine("================================");
        Console.WriteLine("   INFORMÁTICA CARTAGENA S.L.   ");
        Console.WriteLine("================================");
        Console.WriteLine("Tipo de venta: Tienda Física");
        double iva1 = sub1 * 0.21;
        double total1 = sub1 + iva1;
        Console.WriteLine($"Base: {sub1}€ | IVA: {iva1}€ | Total: {total1}€\n");

        double sub2 = 150.0;
        Console.WriteLine("================================");
        Console.WriteLine("   INFORMÁTICA CARTAGENA S.L.   ");
        Console.WriteLine("================================");
        Console.WriteLine("Tipo de venta: Pedido Online");
        double iva2 = sub2 * 0.21;
        double total2 = sub2 + iva2;
        Console.WriteLine($"Base: {sub2}€ | IVA: {iva2}€ | Total: {total2}€\n");
    }
}
