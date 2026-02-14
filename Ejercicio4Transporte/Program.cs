using System;

class Program
{
    static void Main(string[] args)
    {
        // Nombre: Sheyly Michell Turcios Orellana
        // Número de cuenta: 20231930170

        Console.WriteLine("Nombre: Sheyly Michell Turcios Orellana");
        Console.WriteLine("Número de cuenta: 20231930170");
        Console.WriteLine("================================");

        BusUrbano bus = new BusUrbano("BUS123", 40, 80, 5);
        Taxi taxi = new Taxi("TAX456", 4, 120, 20, 8);
        BicicletaElectrica bici = new BicicletaElectrica("BICI789", 1, 25, 2);

        bus.RecorrerKilometros(10);
        bus.RecorrerKilometros(30);

        taxi.RecorrerKilometros(10);
        taxi.RecorrerKilometros(30);

        bici.RecorrerKilometros(10);
        bici.RecorrerKilometros(30);

        bus.MostrarInformacion();
        taxi.MostrarInformacion();
        bici.MostrarInformacion();

        Console.ReadKey();
    }
}