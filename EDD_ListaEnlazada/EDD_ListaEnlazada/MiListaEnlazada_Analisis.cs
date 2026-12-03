using System;
using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    public partial class MiListaEnlazada
    {
        // 7. Determinar si un número es par
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // 8. Determinar si un número es primo
        public bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            if (numero == 2) return true;
            if (numero % 2 == 0) return false;

            int limite = (int)Math.Sqrt(numero);
            for (int i = 3; i <= limite; i += 2)
            {
                if (numero % i == 0) return false;
            }
            return true;
        }

        // 9. Obtener todos los pares (retorna una nueva MiListaEnlazada)
        public MiListaEnlazada ObtenerPares()
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPares = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    listaPares.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, "Obtener Pares");
            return listaPares;
        }

        // 10. Obtener todos los primos (retorna una nueva MiListaEnlazada)
        public MiListaEnlazada ObtenerPrimos()
        {
            Stopwatch sw = Stopwatch.StartNew();
            MiListaEnlazada listaPrimos = new MiListaEnlazada();
            Nodo actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    listaPrimos.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, "Obtener Primos");
            return listaPrimos;
        }
    }
}