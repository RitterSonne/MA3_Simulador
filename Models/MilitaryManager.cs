using System;

namespace MA3_Simulador.Models
{
    public class MilitaryManager
    {
        public int CantidadTropas { get; set; } = 10000;

        // Valor agregado de armamento
        public float PoderFuego { get; set; } = 1.0f;

        // Costo monetario por cada unidad de tropa
        public float CostoMantenimiento { get; set; } = 0.5f;
        public int CapacidadMaxima { get; set; } = 10000;

        // Multiplicador tecnológico (1.0 = normal, 1.2 = superior)
        public float TecnologiaMil { get; set; } = 1.2f;
    }
}