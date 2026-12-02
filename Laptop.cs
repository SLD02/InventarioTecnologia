using System;

namespace InventarioTecnologia;

// CAPÍTULO 4: Herencia. Laptop recibe los atributos y métodos de Producto.
public class Laptop : Producto
{
    public string Procesador { get; set; }
    public int RamGB { get; set; }
    public int AlmacenamientoGB { get; set; }

    // base ejecuta el constructor de la clase padre.
    public Laptop(string codigo, string marca, string modelo, decimal precio,
                  int cantidad, string procesador, int ramGB, int almacenamientoGB)
        : base(codigo, marca, modelo, precio, cantidad)
    {
        Procesador = procesador;
        RamGB = ramGB;
        AlmacenamientoGB = almacenamientoGB;
    }

    // Polimorfismo: override personaliza el método heredado.
    public override void MostrarDatos()
    {
        Console.WriteLine("--- LAPTOP ---");
        base.MostrarDatos();
        Console.WriteLine("Procesador: " + Procesador);
        Console.WriteLine("Memoria RAM: " + RamGB + " GB");
        Console.WriteLine("Almacenamiento: " + AlmacenamientoGB + " GB");
    }
}
