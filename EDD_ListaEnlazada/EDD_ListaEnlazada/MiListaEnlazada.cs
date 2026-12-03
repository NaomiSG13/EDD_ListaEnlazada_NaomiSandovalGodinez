using System;
using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada
{
    public partial class MiListaEnlazada
    {
        private Nodo _inicio;
        private Nodo _fin;
        private int _cantidad;

        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // 1. Agregar al final O(1)
        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);
            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        // 2. Insertar en posición específica (0-indexado)
        public bool Insertar(int valor, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;

            if (posicion == _cantidad)
            {
                Agregar(valor);
                return true;
            }

            Nodo nuevo = new Nodo(valor);
            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                    actual = actual.Siguiente;

                nuevo.Siguiente = actual.Siguiente;
                actual.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }

        // 3a. Eliminar por posición
        public bool EliminarPorPosicion(int posicion)
        {
            if (EstaVacia || posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio.Siguiente;
                if (_inicio == null) _fin = null;
            }
            else
            {
                Nodo actual = _inicio;
                for (int i = 0; i < posicion - 1; i++)
                    actual = actual.Siguiente;

                if (actual.Siguiente == _fin)
                    _fin = actual;

                actual.Siguiente = actual.Siguiente.Siguiente;
            }
            _cantidad--;
            return true;
        }

        // 3b. Eliminar primera aparición por valor
        public bool EliminarPorValor(int valor)
        {
            if (EstaVacia) return false;

            if (_inicio.Dato == valor)
                return EliminarPorPosicion(0);

            Nodo actual = _inicio;
            while (actual.Siguiente != null && actual.Siguiente.Dato != valor)
                actual = actual.Siguiente;

            if (actual.Siguiente == null) return false;

            if (actual.Siguiente == _fin)
                _fin = actual;

            actual.Siguiente = actual.Siguiente.Siguiente;
            _cantidad--;
            return true;
        }

        // 4. Cambiar valor en una posición
        public bool Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            Nodo actual = _inicio;
            for (int i = 0; i < posicion; i++)
                actual = actual.Siguiente;

            actual.Dato = nuevoValor;
            return true;
        }

        // 5. Llenar con valores aleatorios
        public void Llenar(int cantidadElementos, int min = 1, int max = 100000)
        {
            Stopwatch sw = Stopwatch.StartNew();
            Random rnd = new Random();
            for (int i = 0; i < cantidadElementos; i++)
            {
                Agregar(rnd.Next(min, max + 1));
            }
            sw.Stop();
            MedidorTiempo.MostrarTiempo(sw, $"Llenar {cantidadElementos} nodos");
        }

        // 6. Mostrar contenido completo
        public override string ToString()
        {
            if (EstaVacia) return "Lista vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo actual = _inicio;
            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null) sb.Append(" -> ");
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }
    }
}