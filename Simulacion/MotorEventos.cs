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

          
            if (!string.IsNullOrEmpty(nuevoEvento.GrupoCrisis))
            {
                if (!CrisisActivas.ContainsKey(nuevoEvento.GrupoCrisis))
                    CrisisActivas[nuevoEvento.GrupoCrisis] = new List<Guid>();

                CrisisActivas[nuevoEvento.GrupoCrisis].Add(nuevoEvento.Id);
            }

           
            FEL = FEL.OrderBy(e => e.TiempoEjecucion).ThenBy(e => e.Prioridad).ToList();
        }

        
        public void ProcesarEventosHasta(int tiempoDestino)
        {
            while (FEL.Any() && FEL.First().TiempoEjecucion <= tiempoDestino && JuegoActivo)
            {
                var eventoActual = FEL.First();
                FEL.Remove(eventoActual);

               
                RelojSimulacion = eventoActual.TiempoEjecucion;

                if (eventoActual.Activo)
                {
                    eventoActual.AccionLogica?.Invoke();

                   
                    if (eventoActual.EsCiclico)
                    {
                        eventoActual.TiempoEjecucion = RelojSimulacion + eventoActual.IntervaloCiclo;
                        PlanificarEvento(eventoActual);
                    }
                }
            }
          
            RelojSimulacion = tiempoDestino;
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