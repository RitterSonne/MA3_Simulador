using System;

namespace MA3_Simulador.Models
{
    public class Pais
    {
        public string Nombre { get; set; }
        public float IndiceEstabilidad { get; set; } = 100;
        public int NivelCorrupcion { get; set; } = 10;

        // Referencias a los subsistemas (Managers)
        public EconomyManager Economia { get; set; }
        public PopulationManager Poblacion { get; set; }
        public MilitaryManager Milicia { get; set; }

        public Pais(string nombre)
        {
            Nombre = nombre;

            // Inicializamos los managers al crear el país
            Economia = new EconomyManager();
            Poblacion = new PopulationManager();
            Milicia = new MilitaryManager();
        }
    }
}