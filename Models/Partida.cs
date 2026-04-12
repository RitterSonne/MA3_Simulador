using System;
using System.Collections.Generic;
using System.Linq;
using MA3_Simulador.MapaMilitar;
using MA3_Simulador.Simulacion;

namespace MA3_Simulador.Models
{
    public class Partida
    {
        public const int DuenoJugador = 1;
        private const int MaxOrdenesMilitaresPorTurno = 5;
        private const int RefuerzoBasePorTerritorio = 1;

        public MotorEventos Motor { get; } = new MotorEventos();
        public Models.Pais PaisActual { get; set; }
        public Action<string, string> OnAlertaUI;

        public MapaLatam Mapa { get; }
        public int TurnoActual { get; private set; }
        public string NombreJugador { get; }
        public string Dificultad { get; }
        public int TurnosMaximos { get; }
        public string PaisSeleccionado { get; set; }
        public Models.DatosPais.InfoPais PaisInicial { get; set; }

        // Managers
        public EconomyManager Economia { get; }
        public MilitaryManager Militar { get; }

        // Registro de acciones tomadas manualmente durante el turno
        private readonly List<string> _accionesDelTurno = new List<string>();
        public IReadOnlyList<string> AccionesDelTurno => _accionesDelTurno.AsReadOnly();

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

            // Managers
            Economia = new EconomyManager();
            Militar = new MilitaryManager();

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
            InicializarSimulacion();
        }

        private void AplicarDatosPaisReal(Models.DatosPais.InfoPais info)
        {
           
            if (Mapa.Territorios.ContainsKey(info.Id))
            {
                var territorio = Mapa.Territorios[info.Id];
                territorio.DuenoId = DuenoJugador;

                
                int tropasIniciales = Math.Max(3, (int)(info.Poblacion / 10000000));
                territorio.Tropas = Math.Min(tropasIniciales, 25); 

               
                AsignarTerritoriosVecinosIniciales(info.Id);

       
                float recursosValor = 0f;
                if (info.RecursosIniciales != null && info.RecursosIniciales.Values.Any())
                    recursosValor = info.RecursosIniciales.Values.Sum();

                float pibEstimado = recursosValor * 10f + (float)info.Poblacion * 0.0001f;
                Economia.Pib = Math.Max(20f, pibEstimado);
                // Mantener el TesoroNacional por defecto (no sobrescribir con Pib*0.1)
                // Economia.TesoroNacional = Math.Max(50f, Economia.Pib * 0.1f);
                Militar.CantidadTropas = Math.Min(5000, territorio.Tropas * 10);
            }
        }

        private void AsignarTerritoriosVecinosIniciales(string idPais)
        {
            
            var expansionInicial = new Dictionary<string, int>
            {
                ["BRA"] = 3, 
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
            RegistrarAccion($"Orden encolada: {origenId} -> {destinoId} ({tropas} tropas)");
            return null;
        }

        public void LimpiarOrdenesPendientes()
        {
            _ordenesPendientes.Clear();
        }

        public void RegistrarAccion(string accion)
        {
            if (!string.IsNullOrWhiteSpace(accion))
                _accionesDelTurno.Add(accion);
        }

        public string ReclutarTropas(string territorioId, int cantidad)
        {
            if (!Mapa.Territorios.ContainsKey(territorioId)) return "Territorio inválido.";
            var terr = Mapa.Territorios[territorioId];
            if (terr.DuenoId != DuenoJugador) return "No controlas el territorio destino.";

            var res = Militar.Reclutar(Economia, cantidad);
            if (res.StartsWith("Reclutadas"))
            {
                
                if (Militar.CantidadTropas >= cantidad)
                {
                    Militar.CantidadTropas -= cantidad;
                    terr.Tropas += cantidad;

                    // Reducir población por reclutamiento (se quitan civiles alista)
                    if (PaisActual != null && PaisActual.Poblacion != null)
                    {
                        int reduccion = cantidad * 10; // cada tropa corresponde a ~10 habitantes
                        PaisActual.Poblacion.TotalHabitantes = Math.Max(0, PaisActual.Poblacion.TotalHabitantes - reduccion);
                        // Pequeña penalización a la felicidad por reclutamiento
                        PaisActual.Poblacion.IndiceFelicidad = Math.Max(0, PaisActual.Poblacion.IndiceFelicidad - Math.Min(5f, cantidad * 0.1f));
                        RegistrarAccion($"Reclutamiento: {cantidad} tropas asignadas a {terr.Nombre} ({territorioId}). Población -{reduccion}.");
                    }

                    return $"Reclutadas {cantidad} tropas y enviadas a {terr.Nombre}.";
                }
                return "Error al asignar tropas reclutadas.";
            }

            return res;
        }

        public string MejorarTecnologiaMilitar(int niveles = 1)
        {
            var res = Militar.MejorarTecnologia(Economia, niveles);
            RegistrarAccion(res);
            return res;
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

           
            float modAtacante = 1.0f + (Militar.TecnologiaMil - 1.0f) * 0.25f + (Militar.PoderFuego - 1.0f) * 0.25f;
            float modDefensor = 1.0f; 

            float poderAtacante = tropasEnviadas * factorAleatorioAtacante * modAtacante;
            float poderDefensor = destino.Tropas * bonoDefensa * factorAleatorioDefensor * modDefensor;

            var resultado = new ResultadoBatalla();

            if (poderAtacante > poderDefensor)
            {
                resultado.Victoria = true;
                resultado.ConquistaRealizada = (destino.DuenoId != DuenoJugador);

                int perdidasAtacante = (int)(tropasEnviadas * 0.2f);
                PaisActual.Poblacion.TotalHabitantes -= (perdidasAtacante * 10);
                int perdidasDefensor = destino.Tropas;

                resultado.TropasAtacantePerdidas = perdidasAtacante;
                resultado.TropasDefensorPerdidas = perdidasDefensor;

                origen.Tropas -= tropasEnviadas;
                int tropasSobrevivientes = tropasEnviadas - perdidasAtacante;

                if (destino.DuenoId != DuenoJugador)
                {
                    destino.DuenoId = DuenoJugador;
                    destino.Tropas = Math.Max(1, tropasSobrevivientes);
                    float botin = 3000f + (destino.Tropas * 500f);
                    Economia.TesoroNacional += botin;
                    PaisActual.IndiceEstabilidad += 5;
                    resultado.Mensaje = $"¡VICTORIA! Conquistaste {destino.Nombre}. Saqueaste ${botin:N0}. Puntos de Estabilidad +5.";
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

                PaisActual.Poblacion.TotalHabitantes -= (perdidasAtacante * 10);

                
                PaisActual.IndiceEstabilidad -= 15;
                PaisActual.Poblacion.IndiceFelicidad -= 10;

                resultado.TropasAtacantePerdidas = perdidasAtacante;
                resultado.TropasDefensorPerdidas = perdidasDefensor;

                origen.Tropas -= perdidasAtacante;
                destino.Tropas -= perdidasDefensor;

                resultado.Mensaje = $"DERROTA HUMILLANTE en {destino.Nombre}. Perdiste {perdidasAtacante} tropas. Estabilidad -15." +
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


        public void InicializarSimulacion()
        {
            PaisActual = new Models.Pais(PaisSeleccionado);

            // Sincronizar managers de la partida con el objeto Pais para que cambios en economía/milicia se reflejen en ambos
            PaisActual.Economia = this.Economia;
            PaisActual.Milicia = this.Militar;

            // Si hay datos reales del país, inicializar población
            if (PaisInicial != null)
            {
                try
                {
                    long pobl = PaisInicial.Poblacion;
                    PaisActual.Poblacion.TotalHabitantes = (int)Math.Max(0, pobl);
                }
                catch { }
            }

          
            Motor.PlanificarEvento(new EventoSimulacion(30, 1, "ECON", "Actualización Mensual", ActualizacionEconomicaMensual, true, 30));

            
            Motor.PlanificarEvento(new EventoSimulacion(15, 5, "CRISIS", "Evaluación Estocástica", EvaluarCrisisAleatoria, true, 15));
        }


        private void ActualizacionEconomicaMensual()
        {
         
            float modFelicidad = PaisActual.Poblacion.IndiceFelicidad / 100f; // Modificador
            float ingresosImpuestos = PaisActual.Poblacion.TotalHabitantes * PaisActual.Economia.TasaImpuestos * modFelicidad;
            float ingresosProduccion = Economia.VenderRecurso("Petróleo", 10); // Ejemplo venta automática

         
            float gastosMilitares = Militar.CantidadTropas * Militar.CostoMantenimiento;
            float gastosSociales = PaisActual.Poblacion.TotalHabitantes * ((PaisActual.Poblacion.NivelSalud + PaisActual.Poblacion.NivelEducacion) / 1000f);
            float interesesDeuda = Economia.CalcularInteresesDeuda();

          
            Economia.TesoroNacional += (ingresosImpuestos + ingresosProduccion);
            Economia.TesoroNacional -= (gastosMilitares + gastosSociales + interesesDeuda);

           
            if (Economia.TesoroNacional < 0)
            {
                PaisActual.Poblacion.IndiceFelicidad -= 10;
                PaisActual.IndiceEstabilidad -= 5;
                OnAlertaUI?.Invoke("Déficit Presupuestario", "El tesoro está en rojo. La felicidad y estabilidad caen.");
            }
            PaisActual.Poblacion.ActualizarDemografia(Economia.TesoroNacional, Economia.TasaImpuestos);
        }


        private void EvaluarCrisisAleatoria()
        {
            Random r = new Random();
            int probabilidad = r.Next(0, 100);

          
            float probPandemia = 5 + (100 - PaisActual.Poblacion.NivelSalud) * 0.2f;
            if (PaisActual.Poblacion.NivelSalud < 40 && probabilidad < probPandemia)
            {
                int muertes = (int)(PaisActual.Poblacion.TotalHabitantes * 0.05); // Muere el 5%
                PaisActual.Poblacion.TotalHabitantes -= muertes;
                Economia.TesoroNacional -= 5000; 
                PaisActual.Poblacion.NivelSalud -= 10;
                OnAlertaUI?.Invoke("¡PANDEMIA!", $"Un virus ha provocado {muertes:N0} muertes. Se gastaron $5000 en emergencias.");
                return; 
            }

            // 2. 
            if (PaisActual.IndiceEstabilidad < 30 || PaisActual.Poblacion.IndiceFelicidad < 20)
            {
                if (probabilidad < 40) 
                {
                    PaisActual.IndiceEstabilidad -= 15;
                    Economia.CapacidadProduccion *= 0.8f; 
                    OnAlertaUI?.Invoke("¡DISTURBIOS Y REVUELTAS!", "La baja felicidad ha causado protestas masivas. La producción cae un 20%.");
                    return;
                }
            }

          
            if (probabilidad < 10) 
            {
                float dineroPerdido = Economia.TesoroNacional * 0.2f;
                Economia.TesoroNacional -= dineroPerdido;
                OnAlertaUI?.Invoke("CRISIS ECONÓMICA GLOBAL", $"Los mercados colapsaron. Perdimos ${dineroPerdido:N0} del tesoro.");
            }
        }


        // Archivo: Models/Partida.cs
        public void IniciarConstruccion(string nombreEdificio, string tipo, int duracionTicks, float costo)
        {
            if (Economia.TesoroNacional >= costo)
            {
                Economia.TesoroNacional -= costo;
                int tiempoFin = Motor.RelojSimulacion + duracionTicks;

                
                Motor.PlanificarEvento(new EventoSimulacion(tiempoFin, 4, "CONST", $"Fin: {nombreEdificio}", () =>
                {
                    
                    if (tipo == "Hospital") PaisActual.Poblacion.NivelSalud += 10f;
                    if (tipo == "Fabrica") Economia.CapacidadProduccion += 50f;
                    if (tipo == "Cuartel") Militar.CapacidadMaxima += 1000;
                    if (tipo == "Escuela") PaisActual.Poblacion.NivelEducacion += 10f;

                    OnAlertaUI?.Invoke("Proyecto Finalizado", $"Se ha completado: {nombreEdificio}. Beneficios aplicados al país.");
                }));

                RegistrarAccion($"Iniciada construcción de {nombreEdificio}.");
            }
            else
            {
                OnAlertaUI?.Invoke("Fondos Insuficientes", $"No tienes los ${costo:N0} necesarios para {nombreEdificio}.");
            }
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

                if (orden.EsAtaque)
                {
                    var resultado = ResolverBatalla(orden.OrigenId, orden.DestinoId, orden.Tropas);
                    log.Add(resultado.Mensaje);
                    if (resultado.ConquistaRealizada)
                    {
                        var dstAfter = Mapa.Territorios[orden.DestinoId];
                        log.Add($"Conquista: {orden.OrigenId} -> {orden.DestinoId} (tropas en destino: {dstAfter.Tropas})");
                    }
                }
                else
                {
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
            }

            _ordenesPendientes.Clear();

           
            if (_accionesDelTurno.Any())
            {
                log.Add("Acciones del jugador este turno:");
                log.AddRange(_accionesDelTurno);
                _accionesDelTurno.Clear();
            }


            var econLogs = Economia.AplicarEfectosFinDeTurno();
            if (econLogs != null && econLogs.Any()) log.AddRange(econLogs);

            int totalRefuerzos = CalcularRefuerzos();
            if (totalRefuerzos > 0)
                log.Add($"Refuerzos: +{totalRefuerzos} tropas repartidas entre territorios del jugador.");

            TurnoActual++;

            return log;
        }
    }
}