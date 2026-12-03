using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EDD_ListaEnlazada
{
    public static class MedidorTiempo
    {
        public static void MostrarTiempo(Stopwatch sw, string proceso)
        {
            TimeSpan ts = sw.Elapsed;
            long nanosegundosTotales = (long)((double)sw.ElapsedTicks / Stopwatch.Frequency * 1_000_000_000);

            Console.WriteLine($"\n--- Rendimiento: {proceso} ---");
            Console.WriteLine($"Minutos:      {ts.Minutes}\n");
            Console.WriteLine($"Segundos:     {ts.Seconds}\n");
            Console.WriteLine($"Milisegundos: {ts.Milliseconds}\n");
            Console.WriteLine($"Nanosegundos: {nanosegundosTotales % 1_000_000} (Total ns: {nanosegundosTotales})\n");
        }
    }
}
