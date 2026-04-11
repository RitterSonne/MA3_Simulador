using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace MA3_Simulador
{
    internal static class Program
    {
     
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
           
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

      
    }
}
