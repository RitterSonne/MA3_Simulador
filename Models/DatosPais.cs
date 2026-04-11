// Nuevo archivo: Models/DatosPais.cs
using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.Models
{
    public static class DatosPais
    {
        public class InfoPais
        {
            public string Nombre { get; set; }
            public string Id { get; set; }
            public long Poblacion { get; set; }
            public string Capital { get; set; }
            public Dictionary<string, float> RecursosIniciales { get; set; }
            public float EstabilidadInicial { get; set; }
            public string Descripcion { get; set; }
            public string[] VecinosMaritimos { get; set; }
        }

        public static readonly Dictionary<string, InfoPais> Catalogo = new Dictionary<string, InfoPais>
        {
            // NORTEAMÉRICA LATINA
            ["MEX"] = new InfoPais
            {
                Id = "MEX",
                Nombre = "México",
                Poblacion = 126000000,
                Capital = "Ciudad de México",
                EstabilidadInicial = 70,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 200,
                    ["Plata"] = 80,
                    ["Oro"] = 60,
                    ["Agricultura"] = 150
                },
                Descripcion = "Gigante petrolero con industria diversificada. Frontera con USA.",
                VecinosMaritimos = new[] { "CUB", "GTM", "USA" }
            },

            // CENTROAMÉRICA
            ["GTM"] = new InfoPais
            {
                Id = "GTM",
                Nombre = "Guatemala",
                Poblacion = 16600000,
                Capital = "Ciudad de Guatemala",
                EstabilidadInicial = 55,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Agricultura"] = 120,
                    ["Oro"] = 40,
                    ["Plata"] = 30
                },
                Descripcion = "Mayor economía centroamericana. Rico en recursos agrícolas y mineros."
            },

            ["PAN"] = new InfoPais
            {
                Id = "PAN",
                Nombre = "Panamá",
                Poblacion = 4300000,
                Capital = "Ciudad de Panamá",
                EstabilidadInicial = 75,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Servicios"] = 200, // Canal de Panamá
                    ["Agricultura"] = 50
                },
                Descripcion = "Hub financiero mundial. Ingresos del Canal de Panamá."
            },

            // GRANDES ANTILLAS
            ["CUB"] = new InfoPais
            {
                Id = "CUB",
                Nombre = "Cuba",
                Poblacion = 11300000,
                Capital = "La Habana",
                EstabilidadInicial = 60,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Níquel"] = 100,
                    ["Cobalto"] = 80,
                    ["Turismo"] = 120
                },
                Descripcion = "Isla socialista con grandes reservas de níquel y cobalto."
            },

            // PEQUEÑAS ANTILLAS
            ["TTO"] = new InfoPais
            {
                Id = "TTO",
                Nombre = "Trinidad y Tobago",
                Poblacion = 1400000,
                Capital = "Puerto España",
                EstabilidadInicial = 70,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 150,
                    ["Gas Natural"] = 200
                },
                Descripcion = "Pequeña isla, gran productora de petróleo y gas."
            },

            // ANDES - PETRÓLEO
            ["VEN"] = new InfoPais
            {
                Id = "VEN",
                Nombre = "Venezuela",
                Poblacion = 28000000,
                Capital = "Caracas",
                EstabilidadInicial = 40, // Crisis política
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 500, // ¡Mayor reserva mundial!
                    ["Oro"] = 100,
                    ["Diamantes"] = 60
                },
                Descripcion = "Mayores reservas de petróleo probadas del planeta. Inestabilidad política alta."
            },

            ["COL"] = new InfoPais
            {
                Id = "COL",
                Nombre = "Colombia",
                Poblacion = 50000000,
                Capital = "Bogotá",
                EstabilidadInicial = 65,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 120,
                    ["Café"] = 200,
                    ["Esmeraldas"] = 90,
                    ["Oro"] = 100,
                    ["Coca"] = 80 // Conflictivo pero real
                },
                Descripcion = "Diversidad de recursos: petróleo, café, esmeraldas, oro."
            },

            ["ECU"] = new InfoPais
            {
                Id = "ECU",
                Nombre = "Ecuador",
                Poblacion = 17600000,
                Capital = "Quito",
                EstabilidadInicial = 60,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 100,
                    ["Bananas"] = 150,
                    ["Cacao"] = 120
                },
                Descripcion = "Exportador petrolero y de bananos. Dolarizado."
            },

            // ANDES - MINERÍA
            ["PER"] = new InfoPais
            {
                Id = "PER",
                Nombre = "Perú",
                Poblacion = 33000000,
                Capital = "Lima",
                EstabilidadInicial = 65,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Oro"] = 180,
                    ["Plata"] = 150,
                    ["Cobre"] = 120,
                    ["Zinc"] = 100,
                    ["Pescado"] = 140
                },
                Descripcion = "Potencia minera: oro, plata, cobre. Rico en pesca."
            },

            ["BOL"] = new InfoPais
            {
                Id = "BOL",
                Nombre = "Bolivia",
                Poblacion = 11700000,
                Capital = "Sucre/La Paz",
                EstabilidadInicial = 55,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Litio"] = 300, // ¡Reservas masivas!
                    ["Gas Natural"] = 150,
                    ["Plata"] = 100,
                    ["Estaño"] = 80
                },
                Descripcion = "El 'Salar de Uyuni': mayor reserva de litio del mundo."
            },

            ["CHL"] = new InfoPais
            {
                Id = "CHL",
                Nombre = "Chile",
                Poblacion = 19000000,
                Capital = "Santiago",
                EstabilidadInicial = 80,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Cobre"] = 400, // Mayor productor mundial
                    ["Litio"] = 200,
                    ["Molibdeno"] = 100,
                    ["Pescado"] = 150
                },
                Descripcion = "Mayor productor de cobre del mundo. Estabilidad económica alta."
            },

            // CONO SUR - AGRICULTURA Y GANADERÍA
            ["ARG"] = new InfoPais
            {
                Id = "ARG",
                Nombre = "Argentina",
                Poblacion = 45000000,
                Capital = "Buenos Aires",
                EstabilidadInicial = 60,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Soja"] = 250,
                    ["Trigo"] = 200,
                    ["Carne"] = 180,
                    ["Petróleo"] = 100,
                    ["Gas"] = 120,
                    ["Litio"] = 80
                },
                Descripcion = "Granero del mundo. Soja, trigo, carne. Vaca Muerta (petróleo)."
            },

            ["URY"] = new InfoPais
            {
                Id = "URY",
                Nombre = "Uruguay",
                Poblacion = 3500000,
                Capital = "Montevideo",
                EstabilidadInicial = 85,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Carne"] = 150,
                    ["Soja"] = 120,
                    ["Celulosa"] = 100
                },
                Descripcion = "Estabilidad institucional ejemplar. Carne de calidad mundial."
            },

            ["PRY"] = new InfoPais
            {
                Id = "PRY",
                Nombre = "Paraguay",
                Poblacion = 7000000,
                Capital = "Asunción",
                EstabilidadInicial = 60,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Soja"] = 180,
                    ["Energía Hidroeléctrica"] = 200, // Itaipú
                    ["Carne"] = 100
                },
                Descripcion = "Itaipú: segunda mayor represa del mundo. Exportador de energía."
            },

            // BRASIL - GIGANTE
            ["BRA"] = new InfoPais
            {
                Id = "BRA",
                Nombre = "Brasil",
                Poblacion = 213000000,
                Capital = "Brasilia",
                EstabilidadInicial = 65,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 180,
                    ["Hierro"] = 300,
                    ["Soja"] = 250,
                    ["Caña de Azúcar"] = 200,
                    ["Manganeso"] = 150,
                    ["Bauxita"] = 120
                },
                Descripcion = "Gigante sudamericano. Petróleo, minerales, agricultura masiva."
            },

            // GUAYANAS
            ["GUY"] = new InfoPais
            {
                Id = "GUY",
                Nombre = "Guyana",
                Poblacion = 800000,
                Capital = "Georgetown",
                EstabilidadInicial = 70,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Petróleo"] = 250, // ¡Boom reciente!
                    ["Bauxita"] = 80
                },
                Descripcion = "Boom petrolero reciente. De los países más pobres a rico."
            },

            ["SUR"] = new InfoPais
            {
                Id = "SUR",
                Nombre = "Surinam",
                Poblacion = 600000,
                Capital = "Paramaribo",
                EstabilidadInicial = 60,
                RecursosIniciales = new Dictionary<string, float>
                {
                    ["Bauxita"] = 150,
                    ["Oro"] = 80
                },
                Descripcion = "Rico en bauxita (aluminio) y oro. Población muy diversa."
            }
        };

        public static InfoPais Obtener(string id)
        {
            return Catalogo.ContainsKey(id) ? Catalogo[id] : null;
        }

        public static List<string> ObtenerTodosLosIds()
        {
            return new List<string>(Catalogo.Keys);
        }

        public static List<InfoPais> ObtenerPorRegion(string region)
        {
            var regiones = new Dictionary<string, string[]>
            {
                ["Norte"] = new[] { "MEX" },
                ["Centroamérica"] = new[] { "GTM", "BLZ", "SLV", "HND", "NIC", "CRI", "PAN" },
                ["Caribe"] = new[] { "CUB", "JAM", "HTI", "DOM", "PRI", "TTO", "BRB", "GRD", "LCA", "VCT", "ATG" },
                ["Andes"] = new[] { "COL", "VEN", "ECU", "PER", "BOL", "CHL" },
                ["Cono Sur"] = new[] { "ARG", "URY", "PRY" },
                ["Brasil"] = new[] { "BRA" },
                ["Guayanas"] = new[] { "GUY", "SUR", "GUF" }
            };

            if (!regiones.ContainsKey(region)) return new List<InfoPais>();

            return regiones[region]
                .Where(id => Catalogo.ContainsKey(id))
                .Select(id => Catalogo[id])
                .ToList();
        }
    }
}