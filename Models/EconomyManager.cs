using System;
using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Models
{
    public class EconomyManager
    {
        public float TesoroNacional { get; set; } = 10000;
        public float TasaImpuestos { get; set; } = 0.15f;
        public float Pib { get; set; } = 50000;

        public float Inflacion { get; set; } = 2.5f;
        public float DeudaExterna { get; set; } = 0; 
        public float CapacidadProduccion { get; set; } = 100;
        public float CapacidadExtraccion { get; set; } = 10;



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


        public float CalcularInteresesDeuda() => DeudaExterna * 0.05f;

        public float VenderRecurso(string tipo, float cantidad)
        {
            if (!Recursos.ContainsKey(tipo) || Recursos[tipo] < cantidad)
                return 0; // No tiene suficiente

            Recursos[tipo] -= (int)cantidad;
            float ingreso = cantidad * PreciosMercado[tipo];
            TesoroNacional += ingreso;
            return ingreso;
        }

        // Método para comprar recursos (importación)
        public bool ComprarRecurso(string tipo, float cantidad)
        {
            float costo = cantidad * PreciosMercado[tipo] * 1.2f; // 20% de impuesto de importación
            if (TesoroNacional < costo) return false;

            TesoroNacional -= costo;
            Recursos[tipo] += (int)cantidad;
            return true;
        }

        // Extracción automática de recursos (si tienes minas/pozos)
        public void ExtraerRecursosNaturales()
        {
            // Extrae recursos basado en edificios mineros activos
            int minasOro = Edificios.Count(e => e.Tipo == "MinaOro" && e.Estado == "Activo");
            int pozosPetroleo = Edificios.Count(e => e.Tipo == "PozoPetroleo" && e.Estado == "Activo");

            if (minasOro > 0) Recursos["Oro"] += minasOro * 5;
            if (pozosPetroleo > 0) Recursos["Petróleo"] += pozosPetroleo * 10;
        }

    public List<Edificio> Edificios { get; set; } = new List<Edificio>();

     
        public float CalcularProduccionReal(float nivelEducacion, float indiceEstabilidad)
        {
            // Fórmula: CapacidadBase * FactorEducación * FactorEstabilidad
            float factorEdu = 1 + (nivelEducacion / 200f); 
            float factorEst = 1 + (indiceEstabilidad / 200f);
            float factorInfra = 1 + (Edificios.Count(e => e.Tipo == "Fabrica" && e.Estado == "Activo") * 0.1f);

            return CapacidadProduccion * factorEdu * factorEst * factorInfra;
        }
    }



}
