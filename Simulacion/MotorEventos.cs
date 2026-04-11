using System;
using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Simulacion
{
    public class MotorEventos
    {
        private List<EventoSimulacion> FEL = new List<EventoSimulacion>();
        public int RelojSimulacion { get; private set; } = 0;
        public bool JuegoActivo { get; set; } = true;

      
        public Dictionary<string, List<Guid>> CrisisActivas { get; set; } = new Dictionary<string, List<Guid>>();

        public void PlanificarEvento(EventoSimulacion nuevoEvento)
        {
            FEL.Add(nuevoEvento);
           
            FEL = FEL.OrderBy(e => e.TiempoEjecucion)
                     .ThenBy(e => e.Prioridad)
                     .ToList();
        }

        public EventoSimulacion SiguienteTick()
        {
            if (!JuegoActivo) return null;

            RelojSimulacion++;

            var eventosAEjecutar = FEL.Where(e => e.TiempoEjecucion <= RelojSimulacion && e.Activo).ToList();

            foreach (var evento in eventosAEjecutar)
            {
           
                FEL.Remove(evento);

           
                evento.AccionLogica?.Invoke();

              
                if (evento.EsCiclico && evento.Activo)
                {
                    evento.TiempoEjecucion = RelojSimulacion + evento.IntervaloCiclo;
                    PlanificarEvento(evento);
                }

                return evento; 
            }

            return null;
        }

       
        public void CancelarCrisis(string nombreCrisis)
        {
            if (CrisisActivas.ContainsKey(nombreCrisis))
            {
                var ids = CrisisActivas[nombreCrisis];
                foreach (var evento in FEL.Where(e => ids.Contains(e.Id)))
                {
                    evento.Activo = false;
                }
                CrisisActivas.Remove(nombreCrisis);
            }
        }

        public List<EventoSimulacion> ObtenerFEL()
        {
            return FEL.Where(e => e.Activo).OrderBy(e => e.TiempoEjecucion).ToList();
        }
    }
}