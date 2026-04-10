using System;
using System.Collections.Generic;

namespace MA3_Simulador.Models
{
    public class EconomyManager
    {
        public float TesoroNacional { get; set; } = 10000;
        public float TasaImpuestos { get; set; } = 0.15f;
        public float Pib { get; set; } = 50000;
        public float Inflacion { get; set; } = 2.5f; // Añadir
        public float DeudaExterna { get; set; } = 0; // Añadir
        public float CapacidadProduccion { get; set; } = 100; // Añadir - página 8 diagrama

        // Recursos naturales (PDF página 3)
        public Dictionary<string, int> Recursos { get; set; } = new Dictionary<string, int>
    {
        {"Petróleo", 0},
        {"Oro", 0},
        {"Uranio", 0},
        {"Agricultura", 100}
    };

        // Intereses de deuda (PDF página 11 pseudocódigo)
        public float CalcularInteresesDeuda() => DeudaExterna * 0.05f;
    }
}