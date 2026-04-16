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
    public partial class menuPrincipal : Form
    {
        public menuPrincipal()
        {
            InitializeComponent();
        }

        private void BTNcliente_Click(object sender, EventArgs e)
        {
            Cliente abrir = new Cliente();
            abrir.Show();
            this.Hide();
        }

        private void BTNdiario_Click(object sender, EventArgs e)
        {
            FRMdiario abrir = new FRMdiario();
            abrir.Show();
            this.Hide();
        }

        private void BTNveiculo_Click(object sender, EventArgs e)
        {
            FRMveiculo abrir = new FRMveiculo();
            abrir.Show();
            this.Hide();
        }

        private void BTNfechar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BTNreserva_Click(object sender, EventArgs e)
        {
            FRMreserva abrir = new FRMreserva();
            abrir.Show();
            this.Hide();
        }
    }
}
