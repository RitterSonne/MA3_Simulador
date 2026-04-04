using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MA3_Simulador.Models
{
    public class Pais
    {
        public string Nombre { get; set; }
        public double Tesoro { get; set; }
        public int Poblacion { get; set; }
        public double Felicidad { get; set; } // 0 a 100
        public double ProduccionIndustrial { get; set; }

        public Pais(string nombre, double tesoro, int poblacion)
        {
            Nombre = nombre;
            Tesoro = tesoro;
            Poblacion = poblacion;
            Felicidad = 100;
            ProduccionIndustrial = 100;
        }
    }
}
