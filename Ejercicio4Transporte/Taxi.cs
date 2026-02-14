using System;

public class Taxi : Vehiculo
{
    private double tarifaBase;
    private double tarifaPorKm;

    public Taxi(string placa, int capacidad, double velocidad, double tarifaBase, double tarifaPorKm)
        : base(placa, capacidad, velocidad)
    {
        this.tarifaBase = tarifaBase;
        this.tarifaPorKm = tarifaPorKm;
    }

    public override double CalcularCostoViaje()
    {
        return tarifaBase + (kilometrosRecorridos * tarifaPorKm);
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("Taxi");
        Console.WriteLine("Kilómetros recorridos: " + kilometrosRecorridos);
        Console.WriteLine("Costo total: " + CalcularCostoViaje());
        Console.WriteLine("--------------------------------");
    }
}