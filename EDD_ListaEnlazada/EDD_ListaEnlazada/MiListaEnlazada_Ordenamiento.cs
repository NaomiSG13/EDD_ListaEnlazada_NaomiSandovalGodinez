using System.Diagnostics;

namespace EDD_ListaEnlazada
{
    public partial class MiListaEnlazada
    {
        // 14. Ordenamiento Burbuja
        public void OrdenamientoBurbuja()
        {
            Stopwatch sw = Stopwatch.StartNew();
            if (_cantidad > 1)
            {
                bool huboIntercambio;
                Nodo limite = null;

                do
                {
                    huboIntercambio = false;
                    Nodo actual = _inicio;

                    while (actual.Siguiente != limite)
                    {
                        if (actual.Dato > actual.Siguiente.Dato)
                        {
                            int temp = actual.Dato;
                            actual.Dato = actual.Siguiente.Dato;
                            actual.Siguiente.Dato = temp;
                            huboIntercambio = true;
                        }
                        actual = actual.Siguiente;
                    }
                    limite = actual;
                } while (huboIntercambio);
            }
            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, "Ordenamiento Burbuja");
        }

        // 15. Ordenamiento Selección
        public void OrdenamientoSeleccion()
        {
            Stopwatch sw = Stopwatch.StartNew();
            Nodo actual = _inicio;

            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo rastreador = actual.Siguiente;

                while (rastreador != null)
                {
                    if (rastreador.Dato < minimo.Dato)
                        minimo = rastreador;

                    rastreador = rastreador.Siguiente;
                }

                if (minimo != actual)
                {
                    int temp = actual.Dato;
                    actual.Dato = minimo.Dato;
                    minimo.Dato = temp;
                }

                actual = actual.Siguiente;
            }
            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, "Ordenamiento Selección");
        }

        // 16. Ordenamiento Inserción (reubicando nodos directamente)
        public void OrdenamientoInsercion()
        {
            Stopwatch sw = Stopwatch.StartNew();
            if (_cantidad > 1)
            {
                Nodo ordenada = null;
                Nodo actual = _inicio;

                while (actual != null)
                {
                    Nodo siguiente = actual.Siguiente;

                    if (ordenada == null || ordenada.Dato >= actual.Dato)
                    {
                        actual.Siguiente = ordenada;
                        ordenada = actual;
                    }
                    else
                    {
                        Nodo temp = ordenada;
                        while (temp.Siguiente != null && temp.Siguiente.Dato < actual.Dato)
                        {
                            temp = temp.Siguiente;
                        }
                        actual.Siguiente = temp.Siguiente;
                        temp.Siguiente = actual;
                    }
                    actual = siguiente;
                }

                _inicio = ordenada;
                Nodo aux = _inicio;
                while (aux != null && aux.Siguiente != null)
                    aux = aux.Siguiente;
                _fin = aux;
            }
            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, "Ordenamiento Inserción");
        }
    }
}
