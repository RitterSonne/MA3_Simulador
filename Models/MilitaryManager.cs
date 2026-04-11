using System;

namespace MA3_Simulador.Models
{
    public class MilitaryManager
    {
        public int CantidadTropas { get; set; } = 10000;

      
        public float PoderFuego { get; set; } = 1.0f;

       
        public float CostoMantenimiento { get; set; } = 0.5f;
        public int CapacidadMaxima { get; set; } = 10000;

      
        public float TecnologiaMil { get; set; } = 1.2f;
    }
}