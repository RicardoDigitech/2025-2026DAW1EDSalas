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
    public partial class FormPadre : Form
    {

        public SalaModel[] cine;

        public FormPadre()
        {
            InitializeComponent();
            cine = new SalaModel[4];
        }

        private void cONFIGURARSALAToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 f1 = new Form1(cine);
            f1.MdiParent = this;
            f1.Show();
        }

        private void vENDERENTRADASToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2(cine);
            f2.MdiParent = this;
            f2.Show();
        }
    }
}
