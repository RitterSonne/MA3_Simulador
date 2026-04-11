using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Simulacion
{
    public class MotorEventos
    {
    
        private List<EventoSimulacion> FEL = new List<EventoSimulacion>();

        public int RelojSimulacion { get; private set; } = 0;
        public bool JuegoActivo { get; set; } = true;

       
        public void PlanificarEvento(EventoSimulacion nuevoEvento)
        {
            FEL.Add(nuevoEvento);
           
            FEL = FEL.OrderBy(e => e.TiempoEjecucion).ThenBy(e => e.Prioridad).ToList();
        }

        
        public EventoSimulacion SiguienteTick()
        {
            if (!JuegoActivo) return null;

            RelojSimulacion++; 

           
            if (FEL.Count > 0 && FEL.First().TiempoEjecucion <= RelojSimulacion)
            {
                EventoSimulacion eventoActual = FEL.First();
                FEL.RemoveAt(0);

                eventoActual.AccionLogica.Invoke(); 

               
                if (eventoActual.EsCiclico)
                {
                    eventoActual.TiempoEjecucion = RelojSimulacion + eventoActual.IntervaloCiclo;
                    PlanificarEvento(eventoActual);
                }

                return eventoActual; 
            }
            return null;
        }

        public List<EventoSimulacion> ObtenerFEL()
        {
            return FEL;
        }
    }
}