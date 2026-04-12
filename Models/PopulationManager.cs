using System;

namespace MA3_Simulador.Models
{
    public class PopulationManager
    {
        public int TotalHabitantes { get; set; } = 5000000;
        public float IndiceFelicidad { get; set; } = 80;
        public float NivelEducacion { get; set; } = 50;
        public float NivelSalud { get; set; } = 50;

        
        public float TasaNatalidad { get; set; } = 0.025f; 

      
        public void ActualizarDemografia(float tesoro, float tasaImpuestos)
        {

            int nacimientos = (int)(TotalHabitantes * TasaNatalidad);
            float mortalidad = (100f - NivelSalud) / 1000f; 
            int defunciones = (int)(TotalHabitantes * mortalidad);

            TotalHabitantes += (nacimientos - defunciones);

           
            float factorEconomia = tesoro > 0 ? 10f : -20f;
            float impactoImpuestos = tasaImpuestos * 100f; 

            float nuevaFelicidad = (NivelSalud + NivelEducacion + factorEconomia - impactoImpuestos) / 2f;

           
            IndiceFelicidad = Math.Max(0, Math.Min(100, nuevaFelicidad));
        }
    }
}