using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MA3_Simulador.Models
{
    public class EventoFuturo
    {
        public string Nombre { get; set; }
        public DateTime TiempoEjecucion { get; set; }
        public Action Accion { get; set; } // Lógica que se ejecutará al cumplirse el tiempo
    }
}