using System;
using System.IO;
using System.Text.Json;

namespace InventarioTecnologia;

internal class Program
{
    const string Archivo = "inventario.json";
    const int Capacidad = 50;

    // CAPÍTULO 3: Arreglos de tamaño fijo. Los contadores indican las
    // posiciones ocupadas, no la capacidad total de los arreglos.
    static Laptop[] laptops = new Laptop[Capacidad];
    static Celular[] celulares = new Celular[Capacidad];
    static int cantidadLaptops = 0;
    static int cantidadCelulares = 0;

    static void Main()
    {
        try
        {
            Cargar();
            Console.WriteLine("Archivo de datos: " + Path.GetFullPath(Archivo));

            // CAPÍTULO 1: do-while muestra el menú al menos una vez.
            int opcion;
            do
            {
                Console.WriteLine("\n====================================");
                Console.WriteLine("     INVENTARIO DE TECNOLOGÍA");
                Console.WriteLine("====================================");
                Console.WriteLine("1. Registrar laptop");
                Console.WriteLine("2. Registrar celular");
                Console.WriteLine("3. Mostrar productos");
                Console.WriteLine("4. Buscar por código");
                Console.WriteLine("5. Calcular valor del inventario");
                Console.WriteLine("6. Salir");
                Console.WriteLine("Referencias registradas: " + (cantidadLaptops + cantidadCelulares));
                Console.Write("Seleccione una opción: ");

                // TryParse evita excepciones cuando se introduce texto en lugar de números.
                if (!int.TryParse(LeerLinea(), out opcion))
                {
                    Console.WriteLine("Ingrese una opción numérica.");
                    continue;
                }

                // switch selecciona las instrucciones según la opción elegida.
                switch (opcion)
                {
                    case 1: RegistrarLaptop(); break;
                    case 2: RegistrarCelular(); break;
                    case 3: MostrarProductos(); break;
                    case 4: Buscar(); break;
                    case 5: MostrarValor(); break;
                    case 6: Console.WriteLine("Programa finalizado."); break;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            } while (opcion != 6);
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("\nEntrada cerrada. Los registros guardados se conservan.");
        }
        catch (Exception error)
        {
            // Si el archivo no se puede recuperar, no se sobrescribe.
            Console.WriteLine("No se pudo continuar: " + error.Message);
        }
    }

    static void RegistrarLaptop()
    {
        if (cantidadLaptops == laptops.Length)
        {
            Console.WriteLine("No hay espacio para más laptops.");
            return;
        }
        string codigo = LeerTexto("Código: ");
        if (ExisteCodigo(codigo))
        {
            Console.WriteLine("Ese código ya está registrado.");
            return;
        }
        string marca = LeerTexto("Marca: ");
        string modelo = LeerTexto("Modelo: ");
        decimal precio = LeerPrecio();
        int cantidad = LeerEntero("Cantidad disponible: ", 0);
        string procesador = LeerTexto("Procesador: ");
        int ram = LeerEntero("Memoria RAM (GB): ", 1);
        int almacenamiento = LeerEntero("Almacenamiento (GB): ", 1);

        // CAPÍTULO 4: new crea un objeto y llama a su constructor.
        Laptop laptop = new Laptop(codigo, marca, modelo, precio, cantidad,
                                  procesador, ram, almacenamiento);
        // CAPÍTULO 3: Guardamos el objeto en la siguiente posición libre.
        laptops[cantidadLaptops] = laptop;
        // Solo confirmamos el registro cuando se guarda correctamente.
        if (IntentarGuardar(cantidadLaptops + 1, cantidadCelulares))
        {
            cantidadLaptops++;
            MostrarProducto(laptop);
        }
    }

    static void RegistrarCelular()
    {
        if (cantidadCelulares == celulares.Length)
        {
            Console.WriteLine("No hay espacio para más celulares.");
            return;
        }
        string codigo = LeerTexto("Código: ");
        if (ExisteCodigo(codigo))
        {
            Console.WriteLine("Ese código ya está registrado.");
            return;
        }
        string marca = LeerTexto("Marca: ");
        string modelo = LeerTexto("Modelo: ");
        decimal precio = LeerPrecio();
        int cantidad = LeerEntero("Cantidad disponible: ", 0);
        string sistema = LeerTexto("Sistema operativo: ");
        int almacenamiento = LeerEntero("Almacenamiento (GB): ", 1);
        int bateria = LeerEntero("Capacidad de batería (mAh): ", 1);
        Celular celular = new Celular(codigo, marca, modelo, precio, cantidad,
                                     sistema, almacenamiento, bateria);
        celulares[cantidadCelulares] = celular;
        if (IntentarGuardar(cantidadLaptops, cantidadCelulares + 1))
        {
            cantidadCelulares++;
            MostrarProducto(celular);
        }
    }

    // CAPÍTULO 4: Polimorfismo. El parámetro Producto acepta Laptop o Celular.
    // Se ejecuta el MostrarDatos correspondiente al tipo real del objeto.
    static void MostrarProducto(Producto producto)
    {
        producto.MostrarDatos();
        Console.WriteLine("------------------------------------");
    }

    static void MostrarProductos()
    {
        if (cantidadLaptops + cantidadCelulares == 0)
            Console.WriteLine("No hay productos registrados.");
        // CAPÍTULO 3: for recorre los elementos ocupados de cada arreglo.
        for (int i = 0; i < cantidadLaptops; i++) MostrarProducto(laptops[i]);
        for (int i = 0; i < cantidadCelulares; i++) MostrarProducto(celulares[i]);
    }

    // CAPÍTULOS 2 Y 3: Búsqueda mediante comparación de cadenas.
    static Producto? BuscarProducto(string codigo)
    {
        for (int i = 0; i < cantidadLaptops; i++)
            if (string.Equals(laptops[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                return laptops[i];
        for (int i = 0; i < cantidadCelulares; i++)
            if (string.Equals(celulares[i].Codigo, codigo, StringComparison.OrdinalIgnoreCase))
                return celulares[i];
        return null;
    }

    static bool ExisteCodigo(string codigo)
    {
        return BuscarProducto(codigo) != null;
    }

    static void Buscar()
    {
        Producto? producto = BuscarProducto(LeerTexto("Código que desea buscar: "));
        if (producto == null) Console.WriteLine("Producto no encontrado.");
        else MostrarProducto(producto);
    }

    static void MostrarValor()
    {
        // CAPÍTULO 1: Acumuladores y operaciones aritméticas.
        decimal totalLaptops = 0;
        decimal totalCelulares = 0;
        long unidades = 0;
        for (int i = 0; i < cantidadLaptops; i++)
        {
            totalLaptops += laptops[i].CalcularValor();
            unidades += laptops[i].Cantidad;
        }
        for (int i = 0; i < cantidadCelulares; i++)
        {
            totalCelulares += celulares[i].CalcularValor();
            unidades += celulares[i].Cantidad;
        }
        Console.WriteLine("\nUnidades disponibles: " + unidades);
        Console.WriteLine("Valor laptops: RD$" + totalLaptops.ToString("N2"));
        Console.WriteLine("Valor celulares: RD$" + totalCelulares.ToString("N2"));
        Console.WriteLine("VALOR TOTAL A PRECIO DE VENTA: RD$" + (totalLaptops + totalCelulares).ToString("N2"));
    }

    static string LeerLinea()
    {
        return Console.ReadLine() ?? throw new EndOfStreamException();
    }

    // CAPÍTULO 2: Trim elimina espacios en los extremos del texto.
    static string LeerTexto(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = LeerLinea().Trim();
            if (texto.Length == 0) Console.WriteLine("Campo obligatorio.");
        } while (texto.Length == 0);
        return texto;
    }

    // CAPÍTULO 1: Validación de números mediante ciclos y condicionales.
    static int LeerEntero(string mensaje, int minimo)
    {
        int numero;
        do
        {
            Console.Write(mensaje);
            if (int.TryParse(LeerLinea(), out numero) && numero >= minimo)
                return numero;
            Console.WriteLine("Ingrese un entero mayor o igual a " + minimo + ".");
        } while (true);
    }

    static decimal LeerPrecio()
    {
        decimal precio;
        do
        {
            Console.Write("Precio unitario en RD$: ");
            // Límite práctico para evitar desbordamientos en los cálculos.
            if (decimal.TryParse(LeerLinea(), out precio) && precio > 0 && precio <= 1000000000m)
                return precio;
            Console.WriteLine("Ingrese un precio positivo de hasta RD$1,000,000,000.");
        } while (true);
    }

    // CAPÍTULO 4: Serialización. Convertimos los objetos en texto JSON.
    static void Guardar(int totalLaptops, int totalCelulares)
    {
        DatosInventario datos = new DatosInventario();
        // Solo copiamos las posiciones utilizadas, sin guardar espacios vacíos.
        datos.Laptops = new Laptop[totalLaptops];
        datos.Celulares = new Celular[totalCelulares];
        for (int i = 0; i < totalLaptops; i++) datos.Laptops[i] = laptops[i];
        for (int i = 0; i < totalCelulares; i++) datos.Celulares[i] = celulares[i];
        string json = JsonSerializer.Serialize(datos, new JsonSerializerOptions { WriteIndented = true });
        // Escribimos primero en un archivo temporal para proteger el anterior.
        File.WriteAllText(Archivo + ".tmp", json);
        File.Move(Archivo + ".tmp", Archivo, true);
    }

    static bool IntentarGuardar(int totalLaptops, int totalCelulares)
    {
        try
        {
            Guardar(totalLaptops, totalCelulares);
            Console.WriteLine("Producto registrado y guardado en JSON.");
            return true;
        }
        catch (Exception error)
        {
            Console.WriteLine("No se pudo guardar el producto: " + error.Message);
            return false;
        }
    }

    // CAPÍTULO 4: Deserialización. Recuperamos objetos guardados anteriormente.
    static void Cargar()
    {
        if (!File.Exists(Archivo))
        {
            Guardar(0, 0);
            return;
        }
        string json = File.ReadAllText(Archivo);
        DatosInventario datos = JsonSerializer.Deserialize<DatosInventario>(json)
            ?? throw new Exception("Archivo JSON vacío o inválido.");
        if (datos.Laptops == null || datos.Celulares == null ||
            datos.Laptops.Length > Capacidad || datos.Celulares.Length > Capacidad)
            throw new Exception("Datos inválidos o capacidad superada.");

        // Validamos lo recuperado antes de usarlo en el menú.
        for (int i = 0; i < datos.Laptops.Length; i++)
        {
            Laptop item = datos.Laptops[i];
            ValidarProducto(item);
            if (string.IsNullOrWhiteSpace(item.Procesador) || item.RamGB <= 0 || item.AlmacenamientoGB <= 0)
                throw new Exception("Laptop con datos inválidos en el JSON.");
            laptops[cantidadLaptops++] = item;
        }
        for (int i = 0; i < datos.Celulares.Length; i++)
        {
            Celular item = datos.Celulares[i];
            ValidarProducto(item);
            if (string.IsNullOrWhiteSpace(item.SistemaOperativo) || item.AlmacenamientoGB <= 0 || item.BateriaMah <= 0)
                throw new Exception("Celular con datos inválidos en el JSON.");
            celulares[cantidadCelulares++] = item;
        }
    }

    static void ValidarProducto(Producto? producto)
    {
        if (producto == null || string.IsNullOrWhiteSpace(producto.Codigo) ||
            string.IsNullOrWhiteSpace(producto.Marca) || string.IsNullOrWhiteSpace(producto.Modelo) ||
            producto.Precio <= 0 || producto.Precio > 1000000000m || producto.Cantidad < 0 ||
            ExisteCodigo(producto.Codigo))
            throw new Exception("Producto inválido o código duplicado en el JSON.");
    }
}
