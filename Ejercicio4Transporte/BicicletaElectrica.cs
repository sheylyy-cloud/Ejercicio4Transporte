using System;

public class BicicletaElectrica : Vehiculo
{
    private double costoEnergiaPorKm;

    public BicicletaElectrica(string placa, int capacidad, double velocidad, double costoEnergiaPorKm)
        : base(placa, capacidad, velocidad)
    {
        this.costoEnergiaPorKm = costoEnergiaPorKm;
    }

    public override double CalcularCostoViaje()
    {
        return kilometrosRecorridos * costoEnergiaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Bicicleta Eléctrica");
        Console.WriteLine("Kilómetros recorridos: " + kilometrosRecorridos);
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("--------------------------------");
    }
}