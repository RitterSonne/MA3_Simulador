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
        public string Nombre { get; set; }
        public string Tipo { get; set; } 
        public int TiempoConstruccion { get; set; }
        public float Costo { get; set; }
        public string Estado { get; set; } = "En construcción"; 
}


    }
