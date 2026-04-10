using System;
using System.Collections.Generic;
using System.Linq;

namespace MA3_Simulador.MapaMilitar
{
    // Modelo simplificado de territorio
    public class Territorio
    {
        public string Id { get; set; }
        public string Nombre { get; set; }
        public int DuenoId { get; set; } // 0 neutral, 1 jugador, 2+ IA
        public int Tropas { get; set; }
    }

    public class MapaLatam
    {
        public Dictionary<string, Territorio> Territorios { get; } = new Dictionary<string, Territorio>(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, HashSet<string>> Vecinos { get; } = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        // Normalized coordinates (0..1) for each territory to position overlays on the map image.
        public Dictionary<string, System.Drawing.PointF> CoordenadasNormalized { get; } = new Dictionary<string, System.Drawing.PointF>(StringComparer.OrdinalIgnoreCase);

        public MapaLatam()
        {
            InicializarTerritorios();
            InicializarVecindades();
            InicializarCoordenadas();
        }

        private void AddTerr(string id, string nombre, int dueno = 0, int tropas = 0)
        {
            Territorios[id] = new Territorio { Id = id, Nombre = nombre, DuenoId = dueno, Tropas = tropas };
        }

        private void InicializarCoordenadas()
        {
            // Coordinates are normalized (X: 0..1 left->right, Y: 0..1 top->bottom)
            // These are approximate positions for a typical Latin America map image.
            void Add(string id, float x, float y)
            {
                CoordenadasNormalized[id] = new System.Drawing.PointF(x, y);
            }

            // Mesoamerica
            Add("MEX", 0.18f, 0.18f);
            Add("GTM", 0.20f, 0.28f);
            Add("SLV", 0.22f, 0.34f);
            Add("HND", 0.24f, 0.30f);
            Add("NIC", 0.26f, 0.36f);
            Add("CRI", 0.28f, 0.42f);
            Add("PAN", 0.30f, 0.46f);

            // Northern South America
            Add("COL", 0.38f, 0.38f);
            Add("VEN", 0.48f, 0.36f);
            Add("ECU", 0.36f, 0.46f);
            Add("PER", 0.44f, 0.56f);

            // Central / Southern South America
            Add("BOL", 0.56f, 0.62f);
            Add("BRA", 0.60f, 0.44f);
            Add("PRY", 0.62f, 0.72f);
            Add("URY", 0.72f, 0.78f);
            Add("ARG", 0.72f, 0.86f);
            Add("CHL", 0.78f, 0.72f);

            // Islands
            Add("CUB", 0.14f, 0.22f);
            Add("DOM", 0.16f, 0.24f);
            Add("PRI", 0.18f, 0.20f);
        }

        private void AddVecinos(string id, params string[] vecinos)
        {
            if (!Vecinos.TryGetValue(id, out var set))
            {
                set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                Vecinos[id] = set;
            }
            foreach (var v in vecinos)
                set.Add(v);
        }

        private void InicializarTerritorios()
        {
            // Lista mínima de países LATAM; códigos ISO-like
            AddTerr("MEX", "México", 0, 5);
            AddTerr("GTM", "Guatemala", 0, 2);
            AddTerr("SLV", "El Salvador", 0, 1);
            AddTerr("HND", "Honduras", 0, 1);
            AddTerr("NIC", "Nicaragua", 0, 1);
            AddTerr("CRI", "Costa Rica", 0, 1);
            AddTerr("PAN", "Panamá", 0, 2);

            AddTerr("COL", "Colombia", 0, 3);
            AddTerr("VEN", "Venezuela", 0, 3);
            AddTerr("ECU", "Ecuador", 0, 1);
            AddTerr("PER", "Perú", 0, 2);
            AddTerr("BOL", "Bolivia", 0, 1);
            AddTerr("BRA", "Brasil", 0, 6);
            AddTerr("PRY", "Paraguay", 0, 1);
            AddTerr("URY", "Uruguay", 0, 1);
            AddTerr("ARG", "Argentina", 0, 3);
            AddTerr("CHL", "Chile", 0, 2);

            // Optional islands (no vecinos terrestres for v1)
            AddTerr("CUB", "Cuba", 0, 1);
            AddTerr("DOM", "República Dominicana", 0, 1);
            AddTerr("PRI", "Puerto Rico", 0, 1);
        }

        private void InicializarVecindades()
        {
            // Norteamérica -> Centroamérica
            AddVecinos("MEX", "GTM");
            AddVecinos("GTM", "MEX", "SLV", "HND");
            AddVecinos("SLV", "GTM", "HND");
            AddVecinos("HND", "GTM", "SLV", "NIC");
            AddVecinos("NIC", "HND", "CRI");
            AddVecinos("CRI", "NIC", "PAN");
            AddVecinos("PAN", "CRI", "COL");

            // Sudamérica (rutas terrestres simplificadas)
            AddVecinos("COL", "PAN", "VEN", "ECU", "BRA", "PER");
            AddVecinos("VEN", "COL", "BRA");
            AddVecinos("ECU", "COL", "PER");
            AddVecinos("PER", "ECU", "COL", "BOL", "BRA");
            AddVecinos("BOL", "PER", "BRA", "PRY", "ARG");
            AddVecinos("PRY", "BOL", "BRA", "ARG");
            AddVecinos("ARG", "PRY", "URY", "BOL", "CHL", "BRA");
            AddVecinos("URY", "ARG", "BRA");
            AddVecinos("CHL", "ARG", "PER", "BOL");
            AddVecinos("BRA", "VEN", "COL", "PER", "BOL", "PRY", "URY", "ARG");
        }

        public bool SonVecinos(string idA, string idB)
        {
            if (string.IsNullOrWhiteSpace(idA) || string.IsNullOrWhiteSpace(idB)) return false;
            if (idA.Equals(idB, StringComparison.OrdinalIgnoreCase)) return false;
            if (!Vecinos.TryGetValue(idA, out var vecinos)) return false;
            return vecinos.Contains(idB);
        }

        // Nombre legible para un dueño
        public string NombreDueno(int id)
        {
            if (id == 0) return "Neutral";
            if (id == 1) return "Jugador";
            return $"IA {id}";
        }

        public int ContarTerritoriosPorDueno(int id)
        {
            return Territorios.Values.Count(t => t.DuenoId == id);
        }

        public int TropasTotalesPorDueno(int id)
        {
            return Territorios.Values.Where(t => t.DuenoId == id).Sum(t => t.Tropas);
        }

        // Devuelve líneas resumen ordenadas: Dueño, Nombre (Id) - Tropas
        public IEnumerable<string> LineasResumenOrdenadas()
        {
            return Territorios.Values
                .OrderBy(t => t.DuenoId)
                .ThenBy(t => t.Nombre)
                .Select(t => $"{t.Nombre} ({t.Id}) - Dueño: {NombreDueno(t.DuenoId)} - Tropas: {t.Tropas}");
        }

        // Valida movimiento/ataque: retorna null si OK, o string con mensaje de error
        public string ValidarMovimiento(string origen, string destino, int cantidad, int duenoActual)
        {
            if (!Territorios.ContainsKey(origen)) return "Territorio origen inválido.";
            if (!Territorios.ContainsKey(destino)) return "Territorio destino inválido.";
            if (!SonVecinos(origen, destino)) return "Los territorios no son vecinos.";
            if (cantidad <= 0) return "La cantidad debe ser mayor que 0.";
            var tOrigen = Territorios[origen];
            if (tOrigen.DuenoId != duenoActual) return "No eres dueño del territorio origen.";
            if (tOrigen.Tropas <= cantidad) return "No tienes suficientes tropas (deja al menos 1).";
            return null;
        }

        // Aplica movimiento o combate simple:
        // Si destino es del mismo dueño, simplemente mueve tropas.
        // Si destino es enemigo/neutral, se resuelve combate simple: se resta atacantes vs defensores.
        // Regla v1: atacante envía N tropas; si N > defensa, conquista y deja 1 tropa en origen y (N - defensa) en destino mínimo 1; else defensa queda reducida por N y atacante pierde todas.
        public void AplicarMovimiento(string origen, string destino, int cantidad)
        {
            if (!Territorios.ContainsKey(origen) || !Territorios.ContainsKey(destino)) return;
            var src = Territorios[origen];
            var dst = Territorios[destino];
            if (src.DuenoId == dst.DuenoId)
            {
                // Movimiento interno simple
                src.Tropas -= cantidad;
                dst.Tropas += cantidad;
                return;
            }

            // Combate simple
            int ataque = cantidad;
            int defensa = dst.Tropas;

            if (ataque > defensa)
            {
                // Atacante conquista: deja al menos 1 tropa en origen después del movimiento
                src.Tropas -= cantidad;
                int sobrante = ataque - defensa;
                dst.DuenoId = src.DuenoId;
                dst.Tropas = Math.Max(1, sobrante);
                // Asegurar que origen tiene al menos 1
                if (src.Tropas < 1) src.Tropas = 1;
            }
            else
            {
                // Defensa resiste: reduce defensas, atacante eliminado
                dst.Tropas = Math.Max(0, dst.Tropas - ataque);
                src.Tropas -= cantidad; // attacker losses
                if (src.Tropas < 1) src.Tropas = 1; // ensure origin minimum
            }
        }
    }
}
