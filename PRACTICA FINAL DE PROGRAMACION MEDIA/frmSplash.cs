using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    public partial class frmSplash : Form
    {
        public frmSplash()
        {
            InitializeComponent();
            this.Load += frmSplash_Load;
        }

        private async void frmSplash_Load(object sender, EventArgs e)
        {
            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                lblCarga.Text = i + "%";
                await Task.Delay(25);
            }

            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
        private void progressBar1_Click(object sender, EventArgs e)
        {

        }
    }
}
