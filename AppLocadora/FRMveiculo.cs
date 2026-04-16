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
    public partial class FRMveiculo : Form
    {
        public FRMveiculo()
        {
            InitializeComponent();
        }

        private void btnadicionar_Click(object sender, EventArgs e)
        {
            listBoxVeiculo.Items.Add(string.Format("(0)", TXTnome.Text));
            MessageBox.Show("Item adicionado com sucesso!");
        }

        private void btnremover_Click(object sender, EventArgs e)
        {
            listBoxVeiculo.Items.RemoveAt(listBoxVeiculo.SelectedIndex);
            MessageBox.Show("Item removido com sucesso!");
        }

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            TXTnome.Clear();

        }

        private void btnvoltar_Click(object sender, EventArgs e)
        {
            menuPrincipal abrir = new menuPrincipal();
            abrir.Show();
            this.Hide();
        }
    }
}
