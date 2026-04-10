using System;
using System.Collections.Generic;
using System.Linq;
using MA3_Simulador.MapaMilitar;

namespace MA3_Simulador.Models
{
    public class Partida
    {
        public const int DuenoJugador = 1;
        private const int MaxOrdenesMilitaresPorTurno = 5;
        private const int RefuerzoBasePorTerritorio = 1;

        public string PaisSeleccionado { get; set; }
        public MapaLatam Mapa { get; }
        public int TurnoActual { get; private set; }
        public string NombreJugador { get; }
        public string Dificultad { get; }
        public int TurnosMaximos { get; }

        public class OrdenMilitar
        {
            public string OrigenId { get; set; }
            public string DestinoId { get; set; }
            public int Tropas { get; set; }
            public bool EsAtaque { get; set; }
        }

        private readonly List<OrdenMilitar> _ordenesPendientes = new List<OrdenMilitar>();
        public IReadOnlyList<OrdenMilitar> OrdenesPendientes => _ordenesPendientes.AsReadOnly();

        public Partida(string nombreJugador, string dificultad, int turnosMaximos, string paisSeleccionado)
        {
            NombreJugador = nombreJugador;
            Dificultad = dificultad;
            TurnosMaximos = turnosMaximos;
            TurnoActual = 1;
            Mapa = new MapaLatam();
            // For MVP, assign the player some starting territory troops
            // e.g., give player control of a sample territory
            if (Mapa.Territorios.ContainsKey("MEX"))
            {
                Mapa.Territorios["MEX"].DuenoId = DuenoJugador;
                Mapa.Territorios["MEX"].Tropas = 5;
            }

            PaisSeleccionado = paisSeleccionado;
            Mapa = new MapaLatam();
        }

        // Encola una orden; devuelve null si OK o mensaje de error
        public string EncolarOrden(string origenId, string destinoId, int tropas)
        {
            if (_ordenesPendientes.Count >= MaxOrdenesMilitaresPorTurno)
                return $"Máximo de {MaxOrdenesMilitaresPorTurno} órdenes por turno alcanzado.";

            var err = Mapa.ValidarMovimiento(origenId, destinoId, tropas, DuenoJugador);
            if (err != null) return err;

            var orden = new OrdenMilitar
            {
                OrigenId = origenId,
                DestinoId = destinoId,
                Tropas = tropas,
                EsAtaque = Mapa.Territorios.ContainsKey(destinoId) && Mapa.Territorios[destinoId].DuenoId != DuenoJugador
            };
            _ordenesPendientes.Add(orden);
            return null;
        }

        public void LimpiarOrdenesPendientes()
        {
            _ordenesPendientes.Clear();
        }

        // Aplica todas las órdenes en FIFO, añade refuerzos y avanza el turno.
        // Devuelve log de acciones realizadas.
        public List<string> AplicarFinDeTurno()
        {
            var log = new List<string>();

            // Ejecutar órdenes encoladas
            foreach (var orden in _ordenesPendientes.ToList())
            {
                if (!Mapa.Territorios.ContainsKey(orden.OrigenId) || !Mapa.Territorios.ContainsKey(orden.DestinoId))
                {
                    log.Add($"Orden inválida: {orden.OrigenId} -> {orden.DestinoId}");
                    continue;
                }

                var dstBefore = Mapa.Territorios[orden.DestinoId];
                int dstOwnerBefore = dstBefore.DuenoId;

                Mapa.AplicarMovimiento(orden.OrigenId, orden.DestinoId, orden.Tropas);

                var dstAfter = Mapa.Territorios[orden.DestinoId];
                if (dstOwnerBefore != dstAfter.DuenoId)
                {
                    log.Add($"Conquista: {orden.OrigenId} -> {orden.DestinoId} (tropas en destino: {dstAfter.Tropas})");
                }
                else
                {
                    log.Add($"Orden ejecutada: {orden.OrigenId} -> {orden.DestinoId} ({orden.Tropas} tropas). Defensor resto: {dstAfter.Tropas}");
                }
            }

            // Limpiar órdenes
            _ordenesPendientes.Clear();

            // Refuerzos por territorio del jugador
            int totalRefuerzos = 0;
            foreach (var t in Mapa.Territorios.Values.Where(t => t.DuenoId == DuenoJugador))
            {
                t.Tropas += RefuerzoBasePorTerritorio;
                totalRefuerzos += RefuerzoBasePorTerritorio;
            }
            if (totalRefuerzos > 0)
                log.Add($"Refuerzos: +{totalRefuerzos} tropas repartidas entre territorios del jugador.");

            // Avanzar turno
            TurnoActual++;

            return log;
        }
    }
}
