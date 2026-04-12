using System;
using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Models
{
    public class EconomyManager
    {
        
        public float TesoroNacional { get; set; } = 25000;
        public float TasaImpuestos { get; set; } = 0.15f;
        public float Pib { get; set; } = 5000;

        public float Inflacion { get; set; } = 2.5f;
        public float DeudaExterna { get; set; } = 0; 
        public float CapacidadProduccion { get; set; } = 100;
        public float CapacidadExtraccion { get; set; } = 10;

        public float Seguridad { get; set; } = 0.1f;

        public Dictionary<string, int> Recursos { get; set; } = new Dictionary<string, int>
      {
        {"Petróleo", 0},
        {"Oro", 0},
        {"Uranio", 0},
        {"Agricultura", 100}
      };

        public Dictionary<string, float> PreciosMercado { get; set; } = new Dictionary<string, float>
    {
        {"Petróleo", 150},    
        {"Oro", 500},        
        {"Uranio", 800},      
        {"Gas Natural", 120},
        {"Agricultura", 50}
    };

       
        public List<string> PoliticasAplicadas { get; } = new List<string>();

        public float CalcularInteresesDeuda() => DeudaExterna * 0.05f;

        public float VenderRecurso(string tipo, float cantidad)
        {
            if (!Recursos.ContainsKey(tipo) || Recursos[tipo] < cantidad)
                return 0; 

            Recursos[tipo] -= (int)cantidad;
            float ingreso = cantidad * PreciosMercado[tipo];
            TesoroNacional += ingreso;
            return ingreso;
        }

      
        public bool ComprarRecurso(string tipo, float cantidad)
        {
            float costo = cantidad * PreciosMercado[tipo] * 1.2f; 
            if (TesoroNacional < costo) return false;

            TesoroNacional -= costo;
            Recursos[tipo] += (int)cantidad;
            return true;
        }

       
        public void ExtraerRecursosNaturales()
        {
            
            int minasOro = Edificios.Count(e => e.Tipo == "MinaOro" && e.Estado == "Activo");
            int pozosPetroleo = Edificios.Count(e => e.Tipo == "PozoPetroleo" && e.Estado == "Activo");
            int minasUranio = Edificios.Count(e => e.Tipo == "MinaUranio" && e.Estado == "Activo");
            int fabricas = Edificios.Count(e => e.Tipo == "Fabrica" && e.Estado == "Activo");

            if (minasOro > 0) Recursos["Oro"] += minasOro * 5;
            if (pozosPetroleo > 0) Recursos["Petróleo"] += pozosPetroleo * 10;
            if (minasUranio > 0) Recursos["Uranio"] += minasUranio * 1;

           
            if (fabricas > 0)
            {
                float produccionPorFabrica = 50f; 
              
                Pib += fabricas * 20f;
                TesoroNacional += fabricas * 5f; 
            }
        }

        public List<Edificio> Edificios { get; set; } = new List<Edificio>();

        public float CalcularProduccionReal(float nivelEducacion, float indiceEstabilidad)
        {
           
            float factorEdu = 1 + (nivelEducacion / 200f); 
            float factorEst = 1 + (indiceEstabilidad / 200f);
            float factorInfra = 1 + (Edificios.Count(e => e.Tipo == "Fabrica" && e.Estado == "Activo") * 0.1f);

            return CapacidadProduccion * factorEdu * factorEst * factorInfra;
        }

       
        private readonly Dictionary<string, (float costo, int tiempo)> _costosEdificios = new Dictionary<string, (float, int)>
        {
            { "MinaOro", (800f, 2) },
            { "PozoPetroleo", (1000f, 3) },
            { "Fabrica", (3000f, 3) }, 
            { "MinaUranio", (2000f, 4) },
            { "Puerto", (1200f, 2) }
        };

     
        public Dictionary<string, Tuple<float, int>> ObtenerCatalogoEdificios()
        {
            return _costosEdificios.ToDictionary(kv => kv.Key, kv => Tuple.Create(kv.Value.costo, kv.Value.tiempo));
        }

       
        public string ConstruirEdificio(string tipo, string nombre = null)
        {
            if (string.IsNullOrWhiteSpace(tipo)) return "Tipo de edificio inválido.";
            tipo = tipo.Trim();
            if (!_costosEdificios.ContainsKey(tipo)) return "Tipo de edificio desconocido.";

            var (costo, tiempo) = _costosEdificios[tipo];
            if (TesoroNacional < costo) return "Fondos insuficientes para construir este edificio.";

            TesoroNacional -= costo;
            var e = new Edificio
            {
                Nombre = nombre ?? tipo,
                Tipo = tipo,
                Estado = "En construcción",
                TiempoConstruccionTotal = tiempo,
                TiempoInicio = 0,
                CostoConstruccion = costo
            };
            Edificios.Add(e);
            return $"Construcción iniciada: {e.Nombre} ({tipo}). Costo -${costo:F0}. Tiempo: {tiempo} turnos.";
        }

       
        public string VenderEdificio(string edificioId)
        {
            var edificio = Edificios.FirstOrDefault(x => x.Id == edificioId);
            if (edificio == null) return "Edificio no encontrado.";

            float refundFactor = 0.5f; 
            float refund = edificio.CostoConstruccion * refundFactor;

           
            if (edificio.Estado == "Activo")
            {
                switch (edificio.Tipo)
                {
                    case "Fabrica":
                        CapacidadProduccion = Math.Max(0, CapacidadProduccion - 100f);
                        break;
                    case "MinaOro":
                        CapacidadExtraccion = Math.Max(0, CapacidadExtraccion - 5f);
                        break;
                    case "PozoPetroleo":
                        CapacidadExtraccion = Math.Max(0, CapacidadExtraccion - 8f);
                        break;
                    case "MinaUranio":
                        CapacidadExtraccion = Math.Max(0, CapacidadExtraccion - 2f);
                        break;
                    case "Puerto":
                    
                        Pib = Math.Max(0, Pib - 200f);
                        break;
                }
            }

            Edificios.Remove(edificio);
            TesoroNacional += refund;
            return $"Edificio {edificio.Nombre} vendido/demolido. Reembolso: ${refund:F0}.";
        }

       
        public List<string> ProgresarConstrucciones()
        {
            var logs = new List<string>();
            foreach (var e in Edificios.Where(x => x.Estado != "Activo").ToList())
            {
                e.TiempoInicio += 1;
                if (e.TiempoInicio >= e.TiempoConstruccionTotal)
                {
                    e.Estado = "Activo";
                 
                    switch (e.Tipo)
                    {
                        case "Fabrica":
                            CapacidadProduccion += 100f; 
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}). Capacidad de producción +100.");
                            break;
                        case "MinaOro":
                            CapacidadExtraccion += 5f;
                            Recursos["Oro"] += 10; 
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}). Producción de oro aumentada.");
                            break;
                        case "PozoPetroleo":
                            CapacidadExtraccion += 8f;
                            Recursos["Petróleo"] += 20;
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}). Producción de petróleo aumentada.");
                            break;
                        case "MinaUranio":
                            CapacidadExtraccion += 2f;
                            Recursos["Uranio"] += 2;
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}). Producción de uranio habilitada.");
                            break;
                        case "Puerto":
                            Pib += 200f;
                            TesoroNacional += 100f; 
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}). Comercio y PIB mejorados.");
                            break;
                        default:
                            logs.Add($"Construcción completada: {e.Nombre} ({e.Tipo}).");
                            break;
                    }
                }
                else
                {
                    logs.Add($"Construcción en progreso: {e.Nombre} ({e.Tipo}) - {e.TiempoInicio}/{e.TiempoConstruccionTotal}.");
                }
            }
            return logs;
        }

     
        public string AplicarPolitica(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre)) return "Política inválida.";
            nombre = nombre.Trim();

            switch (nombre)
            {
                case "Plan de Vivienda Pública":
                    {
                        float costo = 500f;
                        if (TesoroNacional < costo) return "Fondos insuficientes para Plan de Vivienda Pública.";
                        TesoroNacional -= costo;
                        CapacidadProduccion += 3f;
                        PoliticasAplicadas.Add(nombre);
                        return $"Plan de Vivienda Pública aplicado: -${costo}, +3 producción.";
                    }
                case "Aranceles a la Importación":
                    {
                        TasaImpuestos += 0.03f;
                        TesoroNacional += 300f; 
                        PoliticasAplicadas.Add(nombre);
                        return "Aranceles aplicados: +3% tasa impositiva, ingresos inmediatos +$300.";
                    }
                case "Inversión en Ciberdefensa":
                    {
                        float costo = 400f;
                        if (TesoroNacional < costo) return "Fondos insuficientes para ciberdefensa.";
                        TesoroNacional -= costo;
                        Seguridad += 0.15f;
                        PoliticasAplicadas.Add(nombre);
                        return $"Inversión en ciberdefensa: -${costo}, seguridad +0.15.";
                    }
                case "Subsidio a la Agricultura":
                    {
                        float costo = 200f;
                        if (TesoroNacional < costo) return "Fondos insuficientes para subsidio agrícola.";
                        TesoroNacional -= costo;
                        Recursos["Agricultura"] += 20;
                        PoliticasAplicadas.Add(nombre);
                        return $"Subsidio aplicado: -${costo}, Agricultura +20.";
                    }
                case "Reducción de Impuestos Corporativos":
                    {
                        float reduccion = 0.03f;
                        TasaImpuestos = Math.Max(0f, TasaImpuestos - reduccion);
                        TesoroNacional -= 100f; 
                        PoliticasAplicadas.Add(nombre);
                        return $"Reducción impositiva aplicada: -3% tasa, coste inmediato -$100.";
                    }
                default:
                    return $"Política desconocida: {nombre}";
            }
        }

       
        public List<string> AplicarEfectosFinDeTurno(float nivelEducacion = 50f, float indiceEstabilidad = 50f)
        {
            var logs = new List<string>();

           
            ExtraerRecursosNaturales();
            logs.Add($"Extracción: Oro={Recursos["Oro"]}, Petróleo={Recursos["Petróleo"]}, Agricultura={Recursos["Agricultura"]}.");

           
            var buildLogs = ProgresarConstrucciones();
            if (buildLogs != null && buildLogs.Count > 0) logs.AddRange(buildLogs);

           
            float ingresosImpuestos = Pib * TasaImpuestos / 12f;
            TesoroNacional += ingresosImpuestos;
            logs.Add($"Ingresos fiscales: +${ingresosImpuestos:F0} (Tasa {TasaImpuestos:P0} - mensual).");

            float intereses = CalcularInteresesDeuda();
            if (intereses > 0)
            {
                TesoroNacional -= intereses;
                logs.Add($"Pago de intereses deuda: -${intereses:F2}.");
            }

            
            float produccionReal = CalcularProduccionReal(nivelEducacion, indiceEstabilidad);
            float crecimiento = produccionReal * 0.01f; 
            Pib += crecimiento;
            logs.Add($"Producción estimada: {produccionReal:F0}. PIB creció {crecimiento:F0}.");

          
            Inflacion += 0.01f * (TasaImpuestos - 0.15f);
            logs.Add($"Inflación estimada: {Inflacion:F2}%.");

            return logs;
        }
    }
}
