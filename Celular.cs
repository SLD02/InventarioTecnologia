using System;

namespace InventarioTecnologia;

// CAPÍTULO 4: Otra clase derivada de Producto.
public class Celular : Producto
{
    public string SistemaOperativo { get; set; }
    public int AlmacenamientoGB { get; set; }
    public int BateriaMah { get; set; }

    public Celular(string codigo, string marca, string modelo, decimal precio,
                   int cantidad, string sistemaOperativo, int almacenamientoGB, int bateriaMah)
        : base(codigo, marca, modelo, precio, cantidad)
    {
        SistemaOperativo = sistemaOperativo;
        AlmacenamientoGB = almacenamientoGB;
        BateriaMah = bateriaMah;
    }

    public override void MostrarDatos()
    {
        Console.WriteLine("--- CELULAR ---");
        base.MostrarDatos();
        Console.WriteLine("Sistema operativo: " + SistemaOperativo);
        Console.WriteLine("Almacenamiento: " + AlmacenamientoGB + " GB");
        Console.WriteLine("Batería: " + BateriaMah + " mAh");
    }
}
