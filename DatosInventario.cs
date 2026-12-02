namespace InventarioTecnologia;

// CAPÍTULOS 3 Y 4: Contenedor de arreglos para guardar JSON.
// Los arreglos de tipos concretos conservan los datos de cada clase hija.
public class DatosInventario
{
    public Laptop[] Laptops { get; set; } = new Laptop[0];
    public Celular[] Celulares { get; set; } = new Celular[0];
}
