using ClubNatacion.Entidades.Modelos;
using ClubNatacion.Negocios.Utilidades;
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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private async void btnAcceder_Click(object sender, EventArgs e)
        {

            try
            {
                btnAcceder.Enabled = false;
                btnAcceder.Text = "Validando...";

                await Task.Delay(1000);

                UsuarioNegocio negocio = new UsuarioNegocio();
                Usuario usuarioLogueado = negocio.Login(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());

                if (usuarioLogueado != null)
                {
                    MessageBox.Show($"¡Bienvenido, {usuarioLogueado.Username}!", "Aurora Club");
                    if (usuarioLogueado != null)
                    {
                        // Abrimos el Main y le pasamos el usuario
                        frmMain main = new frmMain(usuarioLogueado);
                        main.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Usuario o PIN incorrectos.", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                btnAcceder.Enabled = true;
                btnAcceder.Text = "ACCEDER";
            }
        }
    }
}
        