using System;

namespace MA3_Simulador.Simulacion
{
    public class EventoSimulacion
    {
        public int TiempoEjecucion { get; set; } 
        public int Prioridad { get; set; }      
        public string TipoEvento { get; set; }   
        public string NombreEvento { get; set; }
        public Action AccionLogica { get; set; } 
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