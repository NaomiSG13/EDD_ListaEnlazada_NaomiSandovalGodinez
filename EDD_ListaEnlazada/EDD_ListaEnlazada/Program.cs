using System;



namespace EDD_ListaEnlazada

{

    class Program

    {

        static void Main(string[] args)

        {

            MiListaEnlazada lista = new MiListaEnlazada();

            bool listaOrdenada = false;

            int opcion;



            do

            {

                Console.WriteLine("\n=== MENÚ LISTA ENLAZADA SIMPLE ===");

                Console.WriteLine($"Elementos actuales: {lista.Cantidad}");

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

                    Console.WriteLine("Ingresa un número válido.");

                    continue;

                }



                switch (opcion)

                {

                    case 1:

                        Console.Write("Valor a agregar: ");

                        if (int.TryParse(Console.ReadLine(), out int valAgregar))

                        {

                            lista.Agregar(valAgregar);

                            listaOrdenada = false;

                            Console.WriteLine("Elemento agregado.");

                        }

                        break;



                    case 2:

                        Console.Write("Valor a insertar: ");

                        int.TryParse(Console.ReadLine(), out int valInsertar);

                        Console.Write($"Posición (0 a {lista.Cantidad}): ");

                        int.TryParse(Console.ReadLine(), out int posInsertar);

                        if (lista.Insertar(valInsertar, posInsertar))

                        {

                            listaOrdenada = false;

                            Console.WriteLine("Insertado correctamente.");

                        }

                        else Console.WriteLine("Posición inválida.");

                        break;



                    case 3:

                        Console.Write("Eliminar por (1) Posición o (2) Valor: ");

                        string tipo = Console.ReadLine();

                        if (tipo == "1")

                        {

                            Console.Write("Posición: ");

                            int.TryParse(Console.ReadLine(), out int posDel);

                            Console.WriteLine(lista.EliminarPorPosicion(posDel) ? "Eliminado." : "No encontrado.");

                        }

                        else if (tipo == "2")

                        {

                            Console.Write("Valor: ");

                            int.TryParse(Console.ReadLine(), out int valDel);

                            Console.WriteLine(lista.EliminarPorValor(valDel) ? "Eliminado." : "No encontrado.");

                        }

                        break;



                    case 4:

                        Console.Write("Posición a modificar: ");

                        int.TryParse(Console.ReadLine(), out int posMod);

                        Console.Write("Nuevo valor: ");

                        int.TryParse(Console.ReadLine(), out int nuevoVal);

                        if (lista.Cambiar(posMod, nuevoVal))

                        {

                            listaOrdenada = false;

                            Console.WriteLine("Valor actualizado.");

                        }

                        else Console.WriteLine("Posición inválida.");

                        break;



                    case 5:

                        if (lista.Cantidad > 2000)

                        {

                            Console.Write($"La lista tiene {lista.Cantidad} elementos. Imprimirlos todos tardará un poco. ¿Continuar? (s/n): ");

                            if (Console.ReadLine()?.ToLower() != "s") break;

                        }

                        Console.WriteLine(lista.ToString());

                        break;



                    case 6:

                        Console.Write("Cantidad de elementos a generar (ej. 500000): ");

                        if (int.TryParse(Console.ReadLine(), out int cant) && cant > 0)

                        {

                            lista.Llenar(cant);

                            listaOrdenada = false;

                        }

                        break;



                    case 7:

                        MiListaEnlazada pares = lista.ObtenerPares();

                        Console.WriteLine($"Total de números pares encontrados: {pares.Cantidad}");

                        if (pares.Cantidad <= 100) Console.WriteLine($"Pares: {pares}");

                        break;



                    case 8:

                        MiListaEnlazada primos = lista.ObtenerPrimos();

                        Console.WriteLine($"Total de números primos encontrados: {primos.Cantidad}");

                        if (primos.Cantidad <= 100) Console.WriteLine($"Primos: {primos}");

                        break;



                    case 9:

                        Console.Write("Valor a buscar: ");

                        if (int.TryParse(Console.ReadLine(), out int b1))

                            lista.BusquedaSecuencial(b1);

                        break;



                    case 10:

                        Console.Write("Valor a buscar: ");

                        if (int.TryParse(Console.ReadLine(), out int b2))

                            lista.BusquedaSecuencialMejorada(b2, listaOrdenada);

                        break;



                    case 11:

                        Console.Write("Valor a buscar (todas las apariciones): ");

                        if (int.TryParse(Console.ReadLine(), out int b3))

                            lista.BuscarTodos(b3);

                        break;



                    case 12:

                        Console.WriteLine("Ejecutando Ordenamiento Burbuja...");

                        lista.OrdenamientoBurbuja();

                        listaOrdenada = true;

                        break;



                    case 13:

                        Console.WriteLine("Ejecutando Ordenamiento Selección...");

                        lista.OrdenamientoSeleccion();

                        listaOrdenada = true;

                        break;



                    case 14:

                        Console.WriteLine("Ejecutando Ordenamiento Inserción...");

                        lista.OrdenamientoInsercion();

                        listaOrdenada = true;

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

