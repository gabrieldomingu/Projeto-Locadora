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
    public partial class Cliente : Form
    {
        public Cliente()
        {
            InitializeComponent();
            DesabilitarCampos();
        }

        private void BTNnovo_Click(object sender, EventArgs e)
        {
            HabilitarCampos();
            DesabilitarCampos();
        }
        private void DesabilitarCampos()
        {
            TXTcodigo.Enabled = false;
            TXTnome.Enabled = false;
            TXTcpf.Enabled = false;
        }
        private void HabilitarCampos()
        {
            TXTcodigo.Enabled = true;
            TXTnome.Enabled = true;
            TXTcpf.Enabled = true;
        }

        private void BTNlimpar_Click(object sender, EventArgs e)
        {
            TXTcodigo.Clear();
            TXTnome.Clear();
            TXTcpf.Clear();
        }

        private void BTNvoltar_Click(object sender, EventArgs e)
        {
            menuPrincipal abrir = new menuPrincipal();
            abrir.Show();
            this.Hide();
        }
    }
}
