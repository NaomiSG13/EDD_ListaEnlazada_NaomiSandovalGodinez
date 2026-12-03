using System;
using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    public partial class MiListaEnlazada
    {
        public int BusquedaSecuencial(int valor)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    sw.Stop();
                    Console.WriteLine($"Valor {valor} encontrado en la posición: {posicion}");
                    MedidorTiempo.MostrarTiempo(sw, "Búsqueda Secuencial");
                    return posicion;
                }
                actual = actual.Siguiente;
                posicion++;
            }

            sw.Stop();
            Console.WriteLine($"El valor {valor} no fue encontrado en la lista.");
            MedidorTiempo.MostrarTiempo(sw, "Búsqueda Secuencial");
            return -1;
        }

        public int BusquedaSecuencialMejorada(int valor, bool estaOrdenada = false)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;
            int posicion = 0;
            long comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;
                if (actual.Dato == valor)
                {
                    sw.Stop();
                    Console.WriteLine($"Valor {valor} encontrado en posición: {posicion}");
                    Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
                    MedidorTiempo.MostrarTiempo(sw, "Búsqueda Secuencial Mejorada");
                    return posicion;
                }

                if (estaOrdenada && actual.Dato > valor)
                {
                    break;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            sw.Stop();
            Console.WriteLine($"Valor {valor} no encontrado.");
            Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
            MedidorTiempo.MostrarTiempo(sw, "Búsqueda Secuencial Mejorada");
            return -1;
        }

        public MiListaEnlazada BuscarTodos(int valor)
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }

            sw.Stop();
            if (posiciones.EstaVacia)
                Console.WriteLine($"No se encontraron apariciones de {valor}.");
            else
                Console.WriteLine($"Posiciones encontradas para {valor}: {posiciones}");

            MedidorTiempo.MostrarTiempo(sw, "Buscar Todos");
            return posiciones;
        }
    }
}