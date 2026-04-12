using System;
using System.Collections.Generic;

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

        // Reclutar tropas usando fondos del EconomyManager
        public string Reclutar(EconomyManager economia, int cantidad, float costoUnitario = 10f)
        {
            if (cantidad <= 0) return "Cantidad inválida.";
            if (economia == null) return "Economía no disponible.";

            if ((CantidadTropas + cantidad) > CapacidadMaxima)
                return $"No se puede reclutar: excede capacidad máxima ({CapacidadMaxima}).";

            float costoTotal = cantidad * costoUnitario;
            if (economia.TesoroNacional < costoTotal)
                return "Fondos insuficientes para reclutar las tropas solicitadas.";

            economia.TesoroNacional -= costoTotal;
            CantidadTropas += cantidad;

            return $"Reclutadas {cantidad} tropas. Costo: ${costoTotal:F0}.";
        }

        // Mejorar tecnología militar
        public string MejorarTecnologia(EconomyManager economia, int niveles = 1)
        {
            if (niveles <= 0) return "Niveles inválidos.";
            if (economia == null) return "Economía no disponible.";

            float costoPorNivel = 250f;
            float costoTotal = costoPorNivel * niveles;
            if (economia.TesoroNacional < costoTotal)
                return "Fondos insuficientes para mejoras tecnológicas.";

            economia.TesoroNacional -= costoTotal;
            TecnologiaMil += 0.1f * niveles;
            PoderFuego += 0.1f * niveles;

            return $"Tecnología militar mejorada {niveles} niveles. Costo: ${costoTotal:F0}.";
        }

        public bool PuedeReclutar(int cantidad) => (CantidadTropas + cantidad) <= CapacidadMaxima;
    }
}