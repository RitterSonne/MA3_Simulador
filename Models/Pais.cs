using System;

namespace MA3_Simulador.Models
{
    public class Pais
    {
        public string Nombre { get; set; }
        public float IndiceEstabilidad { get; set; } = 100;
        public int NivelCorrupcion { get; set; } = 10;

        public enum TipoIdeologia { Democracia, Dictadura, Comunismo }
        public TipoIdeologia Ideologia { get; set; }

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

        // En Pais.cs o EconomyManager
        public float CalcularProduccionTotal(PopulationManager pop, MilitaryManager mil)
        {
            // Fórmula basada en el diagrama causal (página 8):
            // CapacidadProducción afecta PIB
            // Educación aumenta eficiencia
            // Infraestructura (inversión) aumenta capacidad

            float baseProd = Economia.CapacidadProduccion;
            float factorEducacion = 1 + (pop.NivelEducacion / 200); // 0.5 a 1.5
            float factorEstabilidad = 1 + (IndiceEstabilidad / 200);

            return baseProd * factorEducacion * factorEstabilidad;
        }

        public void AplicarModificadoresIdeologia()
        {
            switch (Ideologia)
            {
                case TipoIdeologia.Dictadura:
                    // Dictadura: impuestos rinden más, pero estabilidad baja más rápido
                    Economia.TasaImpuestos *= 1.3f;
                    IndiceEstabilidad -= 0.5f; // Decaimiento constante
                    break;
                case TipoIdeologia.Comunismo:
                    // Salud y educación gratuitas pero menos producción
                    Economia.CapacidadProduccion *= 0.8f;
                    Poblacion.NivelSalud += 10;
                    break;
                case TipoIdeologia.Democracia:
                    // Bonificación en felicidad pero impuestos difíciles de subir
                    Poblacion.IndiceFelicidad += 10;
                    break;
            }
        }
    }
}