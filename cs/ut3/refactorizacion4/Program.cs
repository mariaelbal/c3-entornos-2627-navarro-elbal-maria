using refactorizacion4;
class Program
{
    static void Main()
    {
        Personaje heroe = new Personaje(); // Tras pulsar F2 cambiará automáticamente a Personaje
        heroe.Nombre = "Aragorn";
        heroe.Clase = "Guerrero";

        heroe.Inicializar();
        heroe.RecibirDanio(35);
        heroe.Curar(15);
        heroe.GanarExperiencia(120);

        Console.WriteLine(heroe.ObtenerEstado());
    }
}