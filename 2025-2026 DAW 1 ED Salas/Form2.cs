using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _2025_2026_DAW_1_ED_Salas
{
    public partial class Form2 : Form
    {
        private SalaModel[] cine;

        public Form2()
        {
            InitializeComponent();
        }

        public Form2(SalaModel[] cine)
        {
            InitializeComponent();
            this.cine = cine;

            for (int i = 0; i < cine.Length; i++)
            {
                cbSala.Items.Add("Sala " + (i + 1));
            }
        }

        private void cbSala_SelectedIndexChanged(object sender, EventArgs e)
        {
            actualizarLabels();
        }

        private void actualizarLabels()
        {
            float total = 0f;

            SalaModel miSala = cine[cbSala.SelectedIndex];
            lblButacasLibres.Text =
                "Libres: " + miSala.butacasLibres();
            lblPorcentajeOcupacion.Text =
                "Porcentaje: " + miSala.porcentajeOcupacion();
            lblIngresosSala.Text =
                "Ingresos: " + miSala.ingresos();

            foreach (SalaModel s in cine)
            {
                if (s != null)
                {
                    total += s.ingresos();
                }
            }

            lblIngresosTotales.Text =
                "Total: " + total;
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            SalaModel miSala = cine[cbSala.SelectedIndex];
            if (miSala.entraUno())
            {
                actualizarLabels();
            }
            else
            {
                MessageBox.Show("La sala estaba llena");
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            SalaModel miSala = cine[cbSala.SelectedIndex];
            miSala.vaciar();
            actualizarLabels();
        }
    }
}