using System;

namespace MA3_Simulador.Models
{
    public class EconomyManager
    {
        public float TesoroNacional { get; set; } = 10000;

        // Porcentaje que se cobra (Ej: 0.15f = 15%)
        public float TasaImpuestos { get; set; } = 0.15f;

        // Producto Interno Bruto
        public float Pib { get; set; } = 50000;
    }
}