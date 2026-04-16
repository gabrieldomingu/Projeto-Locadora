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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void BTNentrar_Click(object sender, EventArgs e)
        {
            string usuario = "admin";
            int senha = 123;

            usuario = txtusuario.Text;
            senha = Convert.ToInt32(txtsenha.Text);
            if(usuario=="admin" & senha == 123)
            {
                menuPrincipal abrir = new menuPrincipal();
                abrir.Show();
                this.Hide();

            }
            else
            {
                MessageBox.Show("Usuario ou senha incorretos!");
            }
        }

        private void txtsenha_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) 
            {
                BTNentrar.PerformClick();
            }
        }
    }
}
