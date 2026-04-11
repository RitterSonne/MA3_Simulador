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

     
        public EconomyManager Economia { get; set; }
        public PopulationManager Poblacion { get; set; }
        public MilitaryManager Milicia { get; set; }

        public Pais(string nombre)
        {
            Nombre = nombre;

       
            Economia = new EconomyManager();
            Poblacion = new PopulationManager();
            Milicia = new MilitaryManager();
        }


        public float CalcularProduccionTotal(PopulationManager pop, MilitaryManager mil)
        {
           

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
                 
                    Economia.TasaImpuestos *= 1.3f;
                    IndiceEstabilidad -= 0.5f; 
                    break;
                case TipoIdeologia.Comunismo:
                  
                    Economia.CapacidadProduccion *= 0.8f;
                    Poblacion.NivelSalud += 10;
                    break;
                case TipoIdeologia.Democracia:
              
                    Poblacion.IndiceFelicidad += 10;
                    break;
            }
        }
    }
}