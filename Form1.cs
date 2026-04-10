using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MA3_Simulador
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- EVENTOS DE UI ---
        private void btnNuevaPartida_Click(object sender, EventArgs e)
        {
            panelMenu.Visible = false;
            panelDashboard.Visible = true;
            ActualizarDashboard();
            CargarDecisionesDummy();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnAvanzarTurno_Click(object sender, EventArgs e)
        {
            // Aquí irá la lógica de avanzar turno
            MessageBox.Show("Turno avanzado (mock)");
            ActualizarDashboard();
        }

        private void btnVolverMenu_Click(object sender, EventArgs e)
        {
            panelDashboard.Visible = false;
            panelMenu.Visible = true;
        }

        // --- MÉTODOS MOCK ---
        private void ActualizarDashboard()
        {
            // Datos de ejemplo
            lblPais.Text = "País: Simulandia";
            lblTesoro.Text = "Tesoro: $1,000,000";
            lblPoblacion.Text = "Población: 5,000,000";
            lblFelicidad.Text = "Felicidad: 85";
            lblProduccion.Text = "Producción: 120";
        }

        private void CargarDecisionesDummy()
        {
            listDecisiones.Items.Clear();
            listDecisiones.Items.Add("Subir impuestos");
            listDecisiones.Items.Add("Invertir en salud");
            listDecisiones.Items.Add("Reducir gasto militar");
            listDecisiones.Items.Add("Promover exportaciones");
        }
    }
}
