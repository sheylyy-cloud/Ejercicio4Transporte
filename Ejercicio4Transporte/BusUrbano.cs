using System;

public class BusUrbano : Vehiculo
{
    private double tarifaPorKm;

    public BusUrbano(string placa, int capacidad, double velocidad, double tarifaPorKm)
        : base(placa, capacidad, velocidad)
    {
        this.tarifaPorKm = tarifaPorKm;
    }

    public override double CalcularCostoViaje()
    {
        return kilometrosRecorridos * tarifaPorKm;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Bus Urbano");
        Console.WriteLine("Kilómetros recorridos: " + kilometrosRecorridos);
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("--------------------------------");
    }
}