using ClubNatacion.Entidades.Modelos;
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
    public partial class frmMain : Form
    {
        private readonly Usuario _usuarioLogueado;

        private static readonly Color ColorFondoMdi = Color.FromArgb(8, 19, 36);
        private static readonly Color ColorSidebar = Color.FromArgb(12, 26, 48);
        private static readonly Color ColorBotonNormal = Color.FromArgb(18, 38, 68);
        private static readonly Color ColorBotonActivo = Color.FromArgb(224, 184, 108);
        private static readonly Color ColorBotonHover = Color.FromArgb(28, 56, 98);
        private static readonly Color ColorTextoClaro = Color.FromArgb(250, 252, 255);
        private static readonly Color ColorTextoOscuro = Color.FromArgb(8, 19, 36);
        private static readonly Color ColorOro = Color.FromArgb(224, 184, 108);
        private static readonly Color ColorAgua = Color.FromArgb(92, 194, 238);
        private static readonly Color ColorSalir = Color.FromArgb(192, 42, 52);

        private readonly Font _fuenteMenu = new Font("Century Gothic", 11f, FontStyle.Bold);
        private readonly Font _fuenteHeader = new Font("Century Gothic", 13f, FontStyle.Bold);
        private readonly Font _fuenteBienvenidaTitulo = new Font("Century Gothic", 22f, FontStyle.Bold);
        private readonly Font _fuenteBienvenidaSub = new Font("Century Gothic", 12f, FontStyle.Bold);
        private readonly Font _fuenteBadge = new Font("Century Gothic", 9.5f, FontStyle.Bold);

        private Panel _pnlInicioBienvenida;
        private Button _botonActivo;
        private const string TituloApp = "Aurora Club - Natacion";

        public frmMain(Usuario usuario)
        {
            InitializeComponent();
            _usuarioLogueado = usuario;
            DoubleBuffered = true;
            IsMdiContainer = true;
            WindowState = FormWindowState.Maximized;

            ConfigurarControlesBase();
            CrearPantallaInicio();
            MostrarInicioPrincipal();
            FormClosed += FrmMain_FormClosed;
        }

        private void ConfigurarControlesBase()
        {
            foreach (Control c in Controls)
            {
                if (c is MdiClient mdi)
                {
                    mdi.BackColor = ColorFondoMdi;
                }
            }

            if (pnlSidebar != null)
            {
                pnlSidebar.BackColor = ColorSidebar;
                EstilizarContenedorSidebar(pnlSidebar);
            }

            if (pbLogo != null)
            {
                pbLogo.Cursor = Cursors.Hand;
                pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
                pbLogo.Click -= pbLogo_Click;
                pbLogo.Click += pbLogo_Click;
            }

            if (lblMain != null)
            {
                lblMain.Font = _fuenteHeader;
                lblMain.ForeColor = ColorOro;
                lblMain.BackColor = Color.Transparent;
            }
        }

        private void EstilizarContenedorSidebar(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Font = _fuenteMenu;
                    btn.Cursor = Cursors.Hand;

                    if (btn == btnAdios || btn.Text.IndexOf("salir", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        btn.BackColor = ColorSalir;
                        btn.ForeColor = ColorTextoClaro;
                        btn.FlatAppearance.BorderColor = ColorSalir;
                    }
                    else
                    {
                        btn.BackColor = ColorBotonNormal;
                        btn.ForeColor = ColorTextoClaro;
                        btn.FlatAppearance.BorderColor = Color.FromArgb(48, 82, 126);
                        btn.FlatAppearance.MouseOverBackColor = ColorBotonHover;
                    }
                }
                else if (c is Label lbl && lbl != lblMain)
                {
                    lbl.Font = _fuenteMenu;
                    lbl.ForeColor = ColorOro;
                    lbl.BackColor = Color.Transparent;
                }
                else if (c is Panel || c is GroupBox)
                {
                    EstilizarContenedorSidebar(c);
                }
            }
        }

        private void CrearPantallaInicio()
        {
            _pnlInicioBienvenida = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorFondoMdi,
                AutoScroll = true
            };

            string nombreUsuario = _usuarioLogueado != null && !string.IsNullOrWhiteSpace(_usuarioLogueado.Username)
                ? _usuarioLogueado.Username.ToUpper()
                : "INVITADO";

            Label lblClub = new Label
            {
                Text = "AURORA - CLUB DE NATACION",
                Font = _fuenteBadge,
                ForeColor = ColorAgua,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 50)
            };

            Label lblSaludo = new Label
            {
                Text = "BIENVENIDO, " + nombreUsuario,
                Font = _fuenteBienvenidaTitulo,
                ForeColor = ColorOro,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 80)
            };

            Label lblInstruccion = new Label
            {
                Text = "Selecciona un modulo en el menu izquierdo para comenzar.",
                Font = _fuenteBienvenidaSub,
                ForeColor = ColorTextoClaro,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 130)
            };

            Panel lineaCarril = new Panel
            {
                Size = new Size(420, 4),
                BackColor = ColorOro,
                Location = new Point(70, 170)
            };

            Label lblModulosTip = new Label
            {
                Text = "CARRILES ACTIVOS:  ALUMNOS   |   HORARIOS   |   MENSUALIDADES   |   COMPETENCIAS",
                Font = _fuenteBadge,
                ForeColor = Color.FromArgb(170, 194, 222),
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 190)
            };

            Label lblBoletinTitulo = new Label
            {
                Text = "BOLETIN DE NOTICIAS",
                Font = new Font("Century Gothic", 14f, FontStyle.Bold),
                ForeColor = ColorAgua,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(70, 250)
            };

            Panel pnlNoticia1 = CrearTarjetaNoticia(70, 290, "Nuevos Horarios", "Se han actualizado los horarios de los carriles 1 y 2 para el turno de la tarde. Revisa el modulo de Horarios.");
            Panel pnlNoticia2 = CrearTarjetaNoticia(70, 380, "Copa Nacional", "Nuestros nadadores se preparan para la Copa Nacional en Junio. Inscripciones abiertas en el modulo de Competencias.");
            Panel pnlNoticia3 = CrearTarjetaNoticia(70, 470, "Recordatorio de Pago", "Recuerden que el pago de la mensualidad debe realizarse antes del dia 10 de cada mes.");

            _pnlInicioBienvenida.Controls.Add(lblClub);
            _pnlInicioBienvenida.Controls.Add(lblSaludo);
            _pnlInicioBienvenida.Controls.Add(lblInstruccion);
            _pnlInicioBienvenida.Controls.Add(lineaCarril);
            _pnlInicioBienvenida.Controls.Add(lblModulosTip);
            _pnlInicioBienvenida.Controls.Add(lblBoletinTitulo);
            _pnlInicioBienvenida.Controls.Add(pnlNoticia1);
            _pnlInicioBienvenida.Controls.Add(pnlNoticia2);
            _pnlInicioBienvenida.Controls.Add(pnlNoticia3);

            Controls.Add(_pnlInicioBienvenida);
        }

        private Panel CrearTarjetaNoticia(int x, int y, string titulo, string contenido)
        {
            Panel tarjeta = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(700, 80),
                BackColor = Color.FromArgb(15, 33, 58)
            };

            Panel barraLateral = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = ColorAgua
            };

            Label lblTitulo = new Label
            {
                Text = titulo,
                Font = new Font("Century Gothic", 11f, FontStyle.Bold),
                ForeColor = ColorOro,
                Location = new Point(20, 10),
                AutoSize = true
            };

            Label lblContenido = new Label
            {
                Text = contenido,
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = ColorTextoClaro,
                Location = new Point(20, 35),
                Size = new Size(660, 40)
            };

            tarjeta.Controls.Add(barraLateral);
            tarjeta.Controls.Add(lblTitulo);
            tarjeta.Controls.Add(lblContenido);

            return tarjeta;
        }

        private void MostrarInicioPrincipal()
        {
            try
            {
                if (ActiveMdiChild != null)
                {
                    ActiveMdiChild.Close();
                }

                MarcarBotonActivo(null);

                string nombreUsuario = _usuarioLogueado != null && !string.IsNullOrWhiteSpace(_usuarioLogueado.Username)
                    ? _usuarioLogueado.Username.ToUpper()
                    : "INVITADO";

                if (lblMain != null)
                {
                    lblMain.Text = "Aurora - Club de Natacion | Bienvenido, " + nombreUsuario;
                }

                if (_pnlInicioBienvenida != null)
                {
                    _pnlInicioBienvenida.Visible = true;
                    _pnlInicioBienvenida.BringToFront();
                }
            }
            catch (Exception ex)
            {
                ManejarErrorMain("No se pudo volver al inicio principal.", ex);
            }
        }

        private void MarcarBotonActivo(Button btnSeleccionado)
        {
            if (_botonActivo != null && !_botonActivo.IsDisposed && _botonActivo != btnAdios)
            {
                _botonActivo.BackColor = ColorBotonNormal;
                _botonActivo.ForeColor = ColorTextoClaro;
            }

            _botonActivo = btnSeleccionado;

            if (_botonActivo != null && !_botonActivo.IsDisposed && _botonActivo != btnAdios)
            {
                _botonActivo.BackColor = ColorBotonActivo;
                _botonActivo.ForeColor = ColorTextoOscuro;
            }
        }

        private void AbrirFormularioHijo(Form formularioHijo, string tituloModulo, Button btnOrigen)
        {
            if (formularioHijo == null) return;

            try
            {
                Cursor = Cursors.WaitCursor;

                if (ActiveMdiChild != null) ActiveMdiChild.Close();
                if (_pnlInicioBienvenida != null) _pnlInicioBienvenida.Visible = false;
                if (lblMain != null) lblMain.Text = tituloModulo;

                MarcarBotonActivo(btnOrigen);

                formularioHijo.MdiParent = this;
                formularioHijo.Dock = DockStyle.Fill;
                formularioHijo.FormBorderStyle = FormBorderStyle.None;
                formularioHijo.Show();
            }
            catch (Exception ex)
            {
                formularioHijo.Dispose();
                MostrarInicioPrincipal();
                ManejarErrorMain("No se pudo abrir el modulo \"" + tituloModulo + "\".", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void pbLogo_Click(object sender, EventArgs e)
        {
            MostrarInicioPrincipal();
        }

        private void lblMain_Click(object sender, EventArgs e)
        {
            MostrarInicioPrincipal();
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            try
            {
                ConfigurarControlesBase();
                MostrarInicioPrincipal();
            }
            catch (Exception ex)
            {
                ManejarErrorMain("Error al cargar la ventana principal.", ex);
            }
        }

        private void btnAlumnos_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new frmAlumnos(), "Gestion de Alumnos", sender as Button ?? btnAlumnos);
        }

        private void btnHorarios_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new frmHorarios(), "Gestion de Horarios", sender as Button ?? btnHorarios);
        }

        private void btnMensualidades_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new frmMensualidades(), "Gestion de Mensualidades", sender as Button ?? btnMensualidades);
        }

        private void btnCompetencias_Click(object sender, EventArgs e)
        {
            AbrirFormularioHijo(new frmCompetencias(), "Gestion de Competencias", sender as Button ?? btnCompetencias);
        }

        private void btnAdios_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult resultado = MessageBox.Show(
                    "Seguro que desea salir del sistema?",
                    "Salir - " + TituloApp,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);

                if (resultado == DialogResult.Yes)
                {
                    Application.Exit();
                }
            }
            catch (Exception ex)
            {
                ManejarErrorMain("No se pudo cerrar la aplicacion correctamente.", ex);
            }
        }

        private void ManejarErrorMain(string mensajeUsuario, Exception ex)
        {
            RegistrarLogError(ex);
            MessageBox.Show(
                mensajeUsuario + "\n\nDetalle tecnico: " + ex.Message,
                "Error - " + TituloApp,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private void RegistrarLogError(Exception ex)
        {
            try
            {
                string carpetaLogs = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                Directory.CreateDirectory(carpetaLogs);

                string rutaLog = Path.Combine(carpetaLogs, "errores_" + DateTime.Now.ToString("yyyy-MM-dd") + ".log");
                string linea = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + ex.GetType().Name + ": " + ex.Message + Environment.NewLine + ex.StackTrace + Environment.NewLine + new string('-', 60) + Environment.NewLine;

                File.AppendAllText(rutaLog, linea);
            }
            catch
            {
            }
        }

        private void FrmMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            _fuenteMenu.Dispose();
            _fuenteHeader.Dispose();
            _fuenteBienvenidaTitulo.Dispose();
            _fuenteBienvenidaSub.Dispose();
            _fuenteBadge.Dispose();
        }
    }
}
