using System;

namespace MA3_Simulador.Models
{
    public class PopulationManager
    {
        public int TotalHabitantes { get; set; } = 5000000;

        // Va de 0 a 100
        public float IndiceFelicidad { get; set; } = 80;

        // Va de 0 a 100
        public float NivelEducacion { get; set; } = 50;

        // Va de 0 a 100
        public float NivelSalud { get; set; } = 50;
    }
}