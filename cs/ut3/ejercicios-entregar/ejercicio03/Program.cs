using System;

class Program
{
    static void Main()
    {
        string alumno = "Laura Martínez";
        double[] notas = { 7.5, 6.0, 8.2, 5.5 };

        double suma = 0;
        for (int i = 0; i < notas.Length; i++)
        {
            suma += notas[i];
        }
        double media = suma / notas.Length;

        string estado;
        if (media >= 5.0)
        {
            estado = "APROBADO";
        }
        else
        {
            estado = "SUSPENSO";
        }

        Console.WriteLine("----- BOLETÍN DE NOTAS -----");
        Console.WriteLine($"Alumno: {alumno}");
        Console.WriteLine($"Nota media: {media:F2}");
        Console.WriteLine($"Resultado: {estado}");
    }
}