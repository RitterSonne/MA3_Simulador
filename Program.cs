using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
// using System.IO; // not needed
// using System.Drawing; // not needed
// removed automatic image generation; rely on embedded resources or external file

namespace MA3_Simulador
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // The application expects an actual `map_latam.png` file in the application folder or
            // `Properties\Resources\map_latam.png`. Do not auto-generate a placeholder image.

            // Quick preview: start the app showing the map interface directly for UI inspection.
            // Set to 'false' to run the normal main menu.
            bool previewMap = false;
            if (previewMap)
            {
                var partida = new Models.Partida("PreviewPlayer", "Normal", 10, "MEX");
                Application.Run(new FormMapa(partida: partida));
            }
            else
            {
                Application.Run(new FormMainMenu());
            }
        }

        // No image generation: please place a real `map_latam.png` in the application output or
        // in `Properties\Resources\map_latam.png` (set file property to Copy if newer).
    }
}
