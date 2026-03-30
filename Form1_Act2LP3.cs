using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppAct2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void saludoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.frmSaludo frmSaludo = new Formularios.frmSaludo();
            frmSaludo.Show();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void datosPersonalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.frmDatosPersonales frmDatosPersonales = new Formularios.frmDatosPersonales();
            frmDatosPersonales.Show();
        }

        private void operacionesBasicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Formularios.frmOperacionesBasicas frmOperacionesBasicas = new Formularios.frmOperacionesBasicas();
            frmOperacionesBasicas.Show();
        }
    }
}
