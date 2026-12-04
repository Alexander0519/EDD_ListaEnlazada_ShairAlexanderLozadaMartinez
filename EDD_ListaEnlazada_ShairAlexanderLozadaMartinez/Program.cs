using System;

namespace EDD_ListaEnlazada_ShairAlexanderLozadaMartinez
{
    class Program
    {
        static void Main(string[] args)
        {
            MiListaEnlazada lista = new MiListaEnlazada();
            int opcion = 0;

            do
            {
                Console.WriteLine("\n=============================================");
                Console.WriteLine($"   LISTA ENLAZADA SIMPLE (Nodos: {lista.Cantidad:N0})");
                Console.WriteLine("=============================================");
                Console.WriteLine("1. Agregar");
                Console.WriteLine("2. Insertar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Cambiar");
                Console.WriteLine("5. Mostrar Lista");
                Console.WriteLine("6. Llenar Aleatoriamente");
                Console.WriteLine("7. Obtener Pares");
                Console.WriteLine("8. Obtener Primos");
                Console.WriteLine("9. Búsqueda Secuencial");
                Console.WriteLine("10. Búsqueda Mejorada");
                Console.WriteLine("11. Buscar Todos");
                Console.WriteLine("12. Ordenamiento Burbuja");
                Console.WriteLine("13. Ordenamiento Selección");
                Console.WriteLine("14. Ordenamiento Inserción");
                Console.WriteLine("15. Salir");
                Console.Write("Selecciona una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("Entrada inválida. Ingresa un número del 1 al 15.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingresa el valor entero a agregar: ");
                        if (int.TryParse(Console.ReadLine(), out int valAgregar))
                        {
                            lista.Agregar(valAgregar);
                            Console.WriteLine("Elemento agregado al final.");
                        }
                        break;

                    case 2:
                        Console.Write("Ingresa el valor entero a insertar: ");
                        int.TryParse(Console.ReadLine(), out int valInsertar);
                        Console.Write($"Ingresa la posición (0 a {lista.Cantidad}): ");
                        int.TryParse(Console.ReadLine(), out int posInsertar);

                        if (lista.Insertar(valInsertar, posInsertar))
                            Console.WriteLine("Elemento insertado correctamente.");
                        else
                            Console.WriteLine("Posición fuera de rango.");
                        break;

                    case 3:
                        Console.WriteLine("Eliminar por: [1] Posición  [2] Valor");
                        string subOpcion = Console.ReadLine();
                        if (subOpcion == "1")
                        {
                            Console.Write("Ingresa la posición a eliminar: ");
                            int.TryParse(Console.ReadLine(), out int posDel);
                            Console.WriteLine(lista.EliminarPorPosicion(posDel) ? "Nodo eliminado." : "Posición inválida.");
                        }
                        else if (subOpcion == "2")
                        {
                            Console.Write("Ingresa el valor a eliminar: ");
                            int.TryParse(Console.ReadLine(), out int valDel);
                            Console.WriteLine(lista.EliminarPorValor(valDel) ? "Nodo eliminado." : "Valor no encontrado.");
                        }
                        break;

                    case 4:
                        Console.Write("Ingresa la posición a modificar: ");
                        int.TryParse(Console.ReadLine(), out int posMod);
                        Console.Write("Ingresa el nuevo valor: ");
                        int.TryParse(Console.ReadLine(), out int nuevoVal);

                        Console.WriteLine(lista.Cambiar(posMod, nuevoVal) ? "Valor actualizado." : "Posición inválida.");
                        break;

                    case 5:
                        Console.WriteLine("\nContenido de la lista:");
                        Console.WriteLine(lista.ToString());
                        break;

                    case 6:
                        Console.Write("Cantidad de elementos a generar (ej. 500000): ");
                        if (int.TryParse(Console.ReadLine(), out int cant) && cant > 0)
                        {
                            lista.Llenar(cant);
                        }
                        break;

                    case 7:
                        MiListaEnlazada pares = lista.ObtenerPares();
                        Console.WriteLine("Muestra de pares: " + pares.ToString());
                        break;

                    case 8:
                        MiListaEnlazada primos = lista.ObtenerPrimos();
                        Console.WriteLine("Muestra de primos: " + primos.ToString());
                        break;

                    case 9:
                        Console.Write("Valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valBusq))
                            lista.BusquedaSecuencial(valBusq);
                        break;

                    case 10:
                        Console.Write("Valor a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valMej))
                            lista.BusquedaSecuencialMejorada(valMej);
                        break;

                    case 11:
                        Console.Write("Valor repetido a buscar: ");
                        if (int.TryParse(Console.ReadLine(), out int valTodos))
                            lista.BuscarTodos(valTodos);
                        break;

                    case 12:
                        Console.WriteLine("Ejecutando Ordenamiento Burbuja... (Esto tardará varios minutos con 500,000 nodos)");
                        lista.OrdenamientoBurbuja();
                        break;

                    case 13:
                        Console.WriteLine("Ejecutando Ordenamiento Selección... (Esto tardará varios minutos con 500,000 nodos)");
                        lista.OrdenamientoSeleccion();
                        break;

                    case 14:
                        Console.WriteLine("Ejecutando Ordenamiento Inserción...");
                        lista.OrdenamientoInsercion();
                        break;

                    case 15:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 15);
        }
    }
}
