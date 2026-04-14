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
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
        }

        private void TMTsplash_Tick(object sender, EventArgs e)
        {
            if(PGBsplash.Value < 100)
            {
                PGBsplash.Value = PGBsplash.Value + 1;
                LBLnumero.Text = PGBsplash.Value.ToString() + "%";
            }
            else
            {
                TMTsplash.Enabled = false;
                Login abrir = new Login();
                abrir.Show();
                this.Hide();
            }
        }

        private void PGBsplash_Click(object sender, EventArgs e)
        {

        }
    }
}
