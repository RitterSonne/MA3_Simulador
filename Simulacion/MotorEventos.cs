using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Simulacion
{
    public class MotorEventos
    {
        // La FEL (Future Event List)
        private List<EventoSimulacion> FEL = new List<EventoSimulacion>();

        public int RelojSimulacion { get; private set; } = 0;
        public bool JuegoActivo { get; set; } = true;

        // Método para planificar eventos (pág 5 del PDF)
        public void PlanificarEvento(EventoSimulacion nuevoEvento)
        {
            FEL.Add(nuevoEvento);
            // Ordenar la lista: Primero por Tiempo, luego por Prioridad
            FEL = FEL.OrderBy(e => e.TiempoEjecucion).ThenBy(e => e.Prioridad).ToList();
        }

        // El Main Loop que será llamado por un Timer desde la interfaz (pág 19 del PDF)
        public EventoSimulacion SiguienteTick()
        {
            if (!JuegoActivo) return null;

            RelojSimulacion++; // Avanzar el tiempo

            // Procesar FEL (Discrete Event Simulation)
            if (FEL.Count > 0 && FEL.First().TiempoEjecucion <= RelojSimulacion)
            {
                EventoSimulacion eventoActual = FEL.First();
                FEL.RemoveAt(0); // Extraer primero

                eventoActual.AccionLogica.Invoke(); // Ejecutar lógica

                // Si es cíclico, reprogramarlo (pág 20 del PDF)
                if (eventoActual.EsCiclico)
                {
                    eventoActual.TiempoEjecucion = RelojSimulacion + eventoActual.IntervaloCiclo;
                    PlanificarEvento(eventoActual);
                }

                return eventoActual; // Devolvemos el evento para mostrarlo en la UI
            }
            return null; // No hubo evento en este tick
        }

        public List<EventoSimulacion> ObtenerFEL()
        {
            return FEL;
        }
    }
}