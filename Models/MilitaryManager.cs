using System;

namespace MA3_Simulador.Models
{
    public class MilitaryManager
    {
        public int CantidadTropas { get; set; } = 1000;
        public float PoderFuego { get; set; } = 1.0f; 
        public float TecnologiaMil { get; set; } = 1.0f; 
        public float CostoMantenimiento { get; set; } = 0.5f;
        public int CapacidadMaxima { get; set; } = 10000; 
        public bool EnGuerra { get; set; } = false;

        
        public bool PuedeReclutar(int cantidad) => (CantidadTropas + cantidad) <= CapacidadMaxima;
    }
}