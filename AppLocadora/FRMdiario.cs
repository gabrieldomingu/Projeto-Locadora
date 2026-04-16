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
    public partial class FRMdiario : Form
    {
        public FRMdiario()
        {
            InitializeComponent();
            DesabilitarCampos();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            menuPrincipal abrir = new menuPrincipal();
            abrir.Show();
            this.Hide();
        }

        private void BTNlimpar_Click(object sender, EventArgs e)
        {
            TXTcodigo.Clear();
            TXTdata.Clear();
        }

        private void BTNnovo_Click(object sender, EventArgs e)
        {
            HabilitarCampos();
        }

        private void HabilitarCampos()
        {
            TXTdata.Enabled = true;
            TXTcodigo.Enabled = true;
        }

        private void DesabilitarCampos()
        {
            TXTcodigo.Enabled = false;
            TXTdata.Enabled = false;
        }
    }
}
