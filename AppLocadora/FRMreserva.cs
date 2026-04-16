using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppLocadora
{
    public partial class FRMreserva : Form
    {
        public FRMreserva()
        {
            InitializeComponent();
            DesabilitarCampos();
        }

        private void BTNnovo_Click(object sender, EventArgs e)
        {
            HabilitarCampos();
        }

        private void DesabilitarCampos()
        {
            TXTnome.Enabled = false;
            TXTcodigo.Enabled = false;
        }

        private void HabilitarCampos()
        {
            TXTcodigo.Enabled = true;
            TXTnome.Enabled = true;
        }

        private void BTNlimpar_Click(object sender, EventArgs e)
        {
            TXTnome.Clear();
            TXTcodigo.Clear();
        }

        private void BTNvoltar_Click(object sender, EventArgs e)
        {
            menuPrincipal abrir = new menuPrincipal();
            abrir.Show();
            this.Hide();
        }
    }
}
