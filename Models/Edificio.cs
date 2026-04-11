using MA3_Simulador.Simulacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MA3_Simulador.Models
{

    public class Edificio
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nombre { get; set; }
        public string Tipo { get; set; } 
        public string Estado { get; set; } = "En construcción";
        public int TiempoConstruccionTotal { get; set; }
        public int TiempoInicio { get; set; } 
        public float CostoConstruccion { get; set; }
        public float Beneficio { get; set; }

        public override string ToString()
        {
            return $"{Nombre} ({Tipo}) - {Estado}";
        }
    }
}


