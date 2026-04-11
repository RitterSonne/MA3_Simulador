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

        public MapaLatam Mapa { get; }
        public int TurnoActual { get; private set; }
        public string NombreJugador { get; }
        public string Dificultad { get; }
        public int TurnosMaximos { get; }
        public string PaisSeleccionado { get; set; }
        public Models.DatosPais.InfoPais PaisInicial { get; set; }

        public class OrdenMilitar
        {
            public string OrigenId { get; set; }
            public string DestinoId { get; set; }
            public int Tropas { get; set; }
            public bool EsAtaque { get; set; }
        }

        public class ResultadoBatalla
        {
            public bool Victoria { get; set; }
            public string Mensaje { get; set; }
            public int TropasAtacantePerdidas { get; set; }
            public int TropasDefensorPerdidas { get; set; }
            public bool ConquistaRealizada { get; set; }
        }

        private readonly List<OrdenMilitar> _ordenesPendientes = new List<OrdenMilitar>();
        public IReadOnlyList<OrdenMilitar> OrdenesPendientes => _ordenesPendientes.AsReadOnly();

        public Partida(string nombreJugador, string dificultad, int turnosMaximos, string paisSeleccionado = "MEX")
        {
            NombreJugador = nombreJugador;
            Dificultad = dificultad;
            TurnosMaximos = turnosMaximos;
            PaisSeleccionado = paisSeleccionado;
            TurnoActual = 1;
            Mapa = new MapaLatam();

            // Aplicar datos reales del país si existen
            PaisInicial = Models.DatosPais.Obtener(paisSeleccionado);
            if (PaisInicial != null)
            {
                AplicarDatosPaisReal(PaisInicial);
            }
            else
            {
                // Fallback a valores por defecto
                if (Mapa.Territorios.ContainsKey(paisSeleccionado))
                {
                    Mapa.Territorios[paisSeleccionado].DuenoId = DuenoJugador;
                    Mapa.Territorios[paisSeleccionado].Tropas = 10;
                }
            }
        }

        private void AplicarDatosPaisReal(Models.DatosPais.InfoPais info)
        {
            // Asignar territorio inicial
            if (Mapa.Territorios.ContainsKey(info.Id))
            {
                var territorio = Mapa.Territorios[info.Id];
                territorio.DuenoId = DuenoJugador;

                // Tropas iniciales según población relativa (escalado)
                // Brasil: 20 tropas, Guyana: 3 tropas
                int tropasIniciales = Math.Max(3, (int)(info.Poblacion / 10000000));
                territorio.Tropas = Math.Min(tropasIniciales, 25); // Máximo 25 inicial

                // Vecinos inmediatos del mismo dueño (simulando territorios históricos)
                AsignarTerritoriosVecinosIniciales(info.Id);
            }
        }

        private void AsignarTerritoriosVecinosIniciales(string idPais)
        {
            // Países grandes empiezan con más territorios para balance
            var expansionInicial = new Dictionary<string, int>
            {
                ["BRA"] = 3, // Brasil grande
                ["MEX"] = 2,
                ["ARG"] = 2,
                ["VEN"] = 2,
                ["COL"] = 2,
                ["PER"] = 2,
                ["CHL"] = 2,
                ["ECU"] = 1,
                ["BOL"] = 1,
                ["PRY"] = 1,
                ["URY"] = 1,
                ["CUB"] = 1,
                ["GTM"] = 1,
                // Resto: solo su territorio principal
            };

            if (!expansionInicial.ContainsKey(idPais)) return;

            int territoriosExtra = expansionInicial[idPais];
            var vecinos = Mapa.Vecinos[idPais];

            foreach (var vecinoId in vecinos.Take(territoriosExtra))
            {
                if (Mapa.Territorios.ContainsKey(vecinoId) && Mapa.Territorios[vecinoId].DuenoId == 0)
                {
                    Mapa.Territorios[vecinoId].DuenoId = DuenoJugador;
                    Mapa.Territorios[vecinoId].Tropas = 5;
                }
            }
        }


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

    
        public ResultadoBatalla ResolverBatalla(string idOrigen, string idDestino, int tropasEnviadas)
        {
            var origen = Mapa.Territorios[idOrigen];
            var destino = Mapa.Territorios[idDestino];

           
            if (origen.DuenoId != DuenoJugador)
                return new ResultadoBatalla { Victoria = false, Mensaje = "No controlas el territorio origen" };

          
            if (origen.Tropas <= tropasEnviadas)
                return new ResultadoBatalla { Victoria = false, Mensaje = "Debes dejar al menos 1 tropa en origen" };

           
            Random rnd = new Random();
            float factorAleatorioAtacante = 0.8f + (float)rnd.NextDouble() * 0.4f;
            float factorAleatorioDefensor = 0.8f + (float)rnd.NextDouble() * 0.4f;

        
            float bonoDefensa = 1.3f;

          
            float poderAtacante = tropasEnviadas * factorAleatorioAtacante;
            float poderDefensor = destino.Tropas * bonoDefensa * factorAleatorioDefensor;

            var resultado = new ResultadoBatalla();

            if (poderAtacante > poderDefensor)
            {
                
                resultado.Victoria = true;
                resultado.ConquistaRealizada = (destino.DuenoId != DuenoJugador);

               
                int perdidasAtacante = (int)(tropasEnviadas * 0.2f); 
                int perdidasDefensor = destino.Tropas;

                resultado.TropasAtacantePerdidas = perdidasAtacante;
                resultado.TropasDefensorPerdidas = perdidasDefensor;

                
                origen.Tropas -= tropasEnviadas;
                int tropasSobrevivientes = tropasEnviadas - perdidasAtacante;

               
                if (destino.DuenoId != DuenoJugador)
                {
                    destino.DuenoId = DuenoJugador;
                    destino.Tropas = Math.Max(1, tropasSobrevivientes); 
                    resultado.Mensaje = $"¡CONQUISTA! {destino.Nombre} tomado. Pérdidas: {perdidasAtacante} tropas.";
                }
                else
                {
                   
                    destino.Tropas += tropasSobrevivientes;
                    resultado.ConquistaRealizada = false;
                    resultado.Mensaje = $"Refuerzo exitoso. {tropasSobrevivientes} tropas movidas a {destino.Nombre}.";
                }
            }
            else
            {
               
                resultado.Victoria = false;
                resultado.ConquistaRealizada = false;

              
                int perdidasAtacante = (int)(tropasEnviadas * 0.7f);
                int perdidasDefensor = (int)(destino.Tropas * 0.3f); 

                resultado.TropasAtacantePerdidas = perdidasAtacante;
                resultado.TropasDefensorPerdidas = perdidasDefensor;

             
                origen.Tropas -= perdidasAtacante;
                destino.Tropas -= perdidasDefensor;

                resultado.Mensaje = $"DERROTA en {destino.Nombre}. Perdiste {perdidasAtacante} tropas. " +
                                   $"El defensor perdió {perdidasDefensor} tropas.";
            }

            return resultado;
        }

       
        public int CalcularRefuerzos()
        {
            int territoriosControlados = Mapa.ContarTerritoriosPorDueno(DuenoJugador);
            int refuerzos = territoriosControlados * 2; 

           
            var territoriosJugador = Mapa.Territorios.Values
                .Where(t => t.DuenoId == DuenoJugador)
                .ToList();

            if (territoriosJugador.Any())
            {
                int porTerritorio = refuerzos / territoriosJugador.Count;
                foreach (var t in territoriosJugador)
                {
                    t.Tropas += porTerritorio;
                }
            }

            return refuerzos;
        }

       
        public List<string> AplicarFinDeTurno()
        {
            var log = new List<string>();

           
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

          
            _ordenesPendientes.Clear();

           
            int totalRefuerzos = CalcularRefuerzos();
            if (totalRefuerzos > 0)
                log.Add($"Refuerzos: +{totalRefuerzos} tropas repartidas entre territorios del jugador.");

            
            TurnoActual++;

            return log;
        }
    }
}