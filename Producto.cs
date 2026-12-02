using System;

namespace InventarioTecnologia;

// CAPÍTULO 4: Clase padre y encapsulamiento.
public class Producto
{
    private string codigo;
    private string marca;
    private string modelo;
    private decimal precio;
    private int cantidad;

    // Las propiedades públicas permiten acceder a los atributos privados
    // y permiten que System.Text.Json guarde sus valores.
    public string Codigo { get { return codigo; } set { codigo = value; } }
    public string Marca { get { return marca; } set { marca = value; } }
    public string Modelo { get { return modelo; } set { modelo = value; } }
    public decimal Precio { get { return precio; } set { precio = value; } }
    public int Cantidad { get { return cantidad; } set { cantidad = value; } }

    // Constructor: inicializa los datos comunes de cada producto.
    public Producto(string codigo, string marca, string modelo, decimal precio, int cantidad)
    {
        this.codigo = codigo;
        this.marca = marca;
        this.modelo = modelo;
        this.precio = precio;
        this.cantidad = cantidad;
    }

    // CAPÍTULO 1: Operación matemática. Decimal representa importes monetarios.
    public decimal CalcularValor()
    {
        return Precio * Cantidad;
    }

    // CAPÍTULO 4: virtual permite redefinir el método en las clases hijas.
    public virtual void MostrarDatos()
    {
        // CAPÍTULO 2: Concatenación y formato de cadenas.
        Console.WriteLine("Código: " + Codigo);
        Console.WriteLine("Marca: " + Marca);
        Console.WriteLine("Modelo: " + Modelo);
        Console.WriteLine("Precio: RD$" + Precio.ToString("N2"));
        Console.WriteLine("Cantidad: " + Cantidad);
        Console.WriteLine("Valor en inventario: RD$" + CalcularValor().ToString("N2"));
    }
}
