# Inventario de una tienda de tecnología

Aplicación de consola en C# para administrar laptops y celulares.
Requiere SDK .NET 8. No requiere paquetes externos.

## Ejecutar en Mac
1. Descomprime el ZIP.
2. Abre la carpeta InventarioTecnologia en Visual Studio Code.
3. Abre la terminal integrada (Terminal > New Terminal).
4. Ejecuta `dotnet --list-sdks`, `dotnet build` y `dotnet run`.

El archivo inventario.json se crea automáticamente en el directorio desde el que se ejecuta el programa. No lo borres si deseas conservar tus registros.

## Demostración
Registra una laptop (opción 1): código L001, marca Lenovo, modelo IdeaPad, precio 35000, cantidad 3, procesador Core i5, RAM 8, almacenamiento 512.
Registra un celular (opción 2): código C001, marca Samsung, modelo Galaxy A, precio 18000, cantidad 4, sistema Android, almacenamiento 128, batería 5000.
Con la opción 5, el total debe ser RD$177,000.00 (7 unidades). Se trata de valor a precio de venta, no costo contable.
Sal con la opción 6, ejecuta nuevamente `dotnet run` y verifica con la opción 3 que se conservaron los registros.
Prueba también buscar L001 con la opción 4 e intentar registrar un código duplicado.

## Conceptos aplicados
- Cap. 1: tipos, operaciones, if, switch, for, do-while, TryParse, funciones.
- Cap. 2: cadenas, Trim, comparación sin distinguir mayúsculas, concatenación.
- Cap. 3: arreglos de tamaño fijo, índices, recorridos, búsquedas.
- Cap. 4: clases, objetos, propiedades, constructores, encapsulamiento, herencia, virtual/override, serialización y deserialización JSON.

La capacidad es de 50 referencias de cada categoría (100 en total). Los datos no incluyen ventas ni edición de existencias. El programa parte de la estructura de herencia del ejemplo veterinario proporcionado, adaptada a un contexto comercial. Los comentarios por capítulo siguen el temario compartido, no una comprobación independiente del PDF original.
