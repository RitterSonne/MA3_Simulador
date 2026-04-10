using System;

namespace MA3_Simulador.Simulacion
{
    public class EventoSimulacion
    {
        public int TiempoEjecucion { get; set; } // En "ticks" o días
        public int Prioridad { get; set; }       // 1 es más urgente que 5
        public string TipoEvento { get; set; }   // ECON, MIL, SOC, CRISIS
        public string NombreEvento { get; set; }
        public Action AccionLogica { get; set; } // La función que se ejecutará
        public bool EsCiclico { get; set; }
        public int IntervaloCiclo { get; set; }

        public EventoSimulacion(int tiempo, int prioridad, string tipo, string nombre, Action accion, bool ciclico = false, int intervalo = 0)
        {
            TiempoEjecucion = tiempo;
            Prioridad = prioridad;
            TipoEvento = tipo;
            NombreEvento = nombre;
            AccionLogica = accion;
            EsCiclico = ciclico;
            IntervaloCiclo = intervalo;
        }
    }
}