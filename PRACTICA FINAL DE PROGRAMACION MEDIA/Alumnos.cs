using ClubNatacion.Entidades.Modelos;
using ClubNatacion.Entidades.Utilidades;
using ClubNatacion.Negocios.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    public partial class frmAlumnos : Form
    {

        private readonly AlumnoNegocio _negocio = new AlumnoNegocio();

        private static readonly Color ColorFondoBase = Color.FromArgb(8, 19, 36);
        private static readonly Color ColorPanelOscuro = Color.FromArgb(14, 30, 54);
        private static readonly Color ColorTarjeta = Color.FromArgb(18, 38, 68);
        private static readonly Color ColorCampo = Color.FromArgb(15, 33, 60);
        private static readonly Color ColorBordeSutil = Color.FromArgb(46, 82, 126);
        private static readonly Color ColorOro = Color.FromArgb(224, 184, 108);
        private static readonly Color ColorOroBrillo = Color.FromArgb(244, 210, 142);
        private static readonly Color ColorAgua = Color.FromArgb(92, 194, 238);
        private static readonly Color ColorTexto = Color.FromArgb(250, 252, 255);
        private static readonly Color ColorTextoSuave = Color.FromArgb(182, 202, 226);
        private static readonly Color ColorPeligro = Color.FromArgb(192, 42, 52);
        private static readonly Color ColorPeligroHover = Color.FromArgb(222, 60, 70);

        private readonly Font _fuenteTitulo = new Font("Century Gothic", 17f, FontStyle.Bold);
        private readonly Font _fuenteLabel = new Font("Century Gothic", 11f, FontStyle.Bold);
        private readonly Font _fuenteInput = new Font("Century Gothic", 11f, FontStyle.Regular);
        private readonly Font _fuenteBoton = new Font("Century Gothic", 11f, FontStyle.Bold);
        private readonly Font _fuenteHeader = new Font("Century Gothic", 10.5f, FontStyle.Bold);
        private readonly Font _fuenteCelda = new Font("Century Gothic", 10.5f, FontStyle.Regular);
        private readonly Font _fuenteReloj = new Font("Century Gothic", 16f, FontStyle.Bold);
        private readonly Font _fuentePie = new Font("Century Gothic", 9.5f, FontStyle.Bold);
        private readonly Font _fuenteKpiValor = new Font("Century Gothic", 15f, FontStyle.Bold);
        private readonly Font _fuenteKpiTitulo = new Font("Century Gothic", 8.5f, FontStyle.Bold);

        private readonly System.Windows.Forms.Timer _timerReloj = new System.Windows.Forms.Timer();

        private Image _imagenOriginalFondo;
        private Image _imagenProcesadaFondo;

        private Label _lblRelojVivo;
        private Label _lblFechaVivo;
        private Label _lblKpiTotal;
        private Label _lblKpiPagos;
        private Label _lblKpiSeleccion;
        private Panel _pnlResumenSuperior;
        private Panel _pnlPieBarra;

        private const string TituloApp = "Aurora Club - Natacion";

        public frmAlumnos()

        {
            InitializeComponent();
            DoubleBuffered = true;
            ConfigurarFondoPictureBox();
            ConfigurarComponentesExtra();
            ConfigurarTimerReloj();
            ConfigurarEventos();

            
        }

        private void ConfigurarFondoPictureBox()
        {
            if (pbFondo == null)
            {
                return;
            }

            pbFondo.Dock = DockStyle.Fill;
            pbFondo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFondo.SendToBack();

            if (pbFondo.Image != null)
            {
                _imagenOriginalFondo = (Image)pbFondo.Image.Clone();
                AplicarOpacidadAFondo(0.24f);
            }
        }

        private void AplicarOpacidadAFondo(float opacidadImagen)
        {
            if (_imagenOriginalFondo == null || pbFondo == null)
            {
                return;
            }

            int ancho = Math.Max(1, _imagenOriginalFondo.Width);
            int alto = Math.Max(1, _imagenOriginalFondo.Height);

            Bitmap destino = new Bitmap(ancho, alto);
            using (Graphics g = Graphics.FromImage(destino))
            {
                g.Clear(ColorFondoBase);

                ColorMatrix matriz = new ColorMatrix
                {
                    Matrix33 = Math.Max(0f, Math.Min(1f, opacidadImagen))
                };

                using (ImageAttributes atributos = new ImageAttributes())
                {
                    atributos.SetColorMatrix(matriz, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    g.DrawImage(
                        _imagenOriginalFondo,
                        new Rectangle(0, 0, ancho, alto),
                        0,
                        0,
                        ancho,
                        alto,
                        GraphicsUnit.Pixel,
                        atributos);
                }

                using (SolidBrush velo = new SolidBrush(Color.FromArgb(130, ColorFondoBase)))
                {
                    g.FillRectangle(velo, 0, 0, ancho, alto);
                }
            }

            if (_imagenProcesadaFondo != null)
            {
                _imagenProcesadaFondo.Dispose();
            }

            _imagenProcesadaFondo = destino;
            pbFondo.Image = _imagenProcesadaFondo;
        }

        private void ConfigurarComponentesExtra()
        {
            _pnlPieBarra = new Panel
            {
                Height = 68,
                BackColor = ColorPanelOscuro
            };
            Controls.Add(_pnlPieBarra);

            _pnlResumenSuperior = new Panel
            {
                Height = 60,
                BackColor = ColorTarjeta
            };

            Label lblTituloTotal = new Label
            {
                Text = "ALUMNOS",
                ForeColor = ColorTextoSuave,
                Font = _fuenteKpiTitulo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(18, 9)
            };
            _lblKpiTotal = new Label
            {
                Text = "0",
                ForeColor = ColorOro,
                Font = _fuenteKpiValor,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(18, 25)
            };

            Label lblTituloPagos = new Label
            {
                Text = "PAGOS ACTIVOS",
                ForeColor = ColorTextoSuave,
                Font = _fuenteKpiTitulo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(140, 9)
            };
            _lblKpiPagos = new Label
            {
                Text = "0",
                ForeColor = ColorAgua,
                Font = _fuenteKpiValor,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(140, 25)
            };

            Label lblTituloSel = new Label
            {
                Text = "SELECCIONADO",
                ForeColor = ColorTextoSuave,
                Font = _fuenteKpiTitulo,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(295, 9)
            };
            _lblKpiSeleccion = new Label
            {
                Text = "Ninguno",
                ForeColor = ColorTexto,
                Font = _fuenteLabel,
                BackColor = Color.Transparent,
                AutoSize = true,
                Location = new Point(295, 27)
            };

            _pnlResumenSuperior.Controls.Add(lblTituloTotal);
            _pnlResumenSuperior.Controls.Add(_lblKpiTotal);
            _pnlResumenSuperior.Controls.Add(lblTituloPagos);
            _pnlResumenSuperior.Controls.Add(_lblKpiPagos);
            _pnlResumenSuperior.Controls.Add(lblTituloSel);
            _pnlResumenSuperior.Controls.Add(_lblKpiSeleccion);

            Controls.Add(_pnlResumenSuperior);

            _lblRelojVivo = new Label
            {
                AutoSize = true,
                ForeColor = ColorTexto,
                Font = _fuenteReloj,
                BackColor = Color.Transparent,
                Text = DateTime.Now.ToString("HH:mm:ss")
            };

            _lblFechaVivo = new Label
            {
                AutoSize = true,
                ForeColor = ColorOro,
                Font = _fuentePie,
                BackColor = Color.Transparent,
                Text = DateTime.Now.ToString("dd/MM/yyyy")
            };

            Controls.Add(_lblRelojVivo);
            Controls.Add(_lblFechaVivo);

            AjustarTablaYElementos();
            OrdenarCapas();
        }

        private void OrdenarCapas()
        {
            if (pbFondo != null)
            {
                pbFondo.SendToBack();
            }
            if (_pnlPieBarra != null)
            {
                _pnlPieBarra.BringToFront();
            }
            if (_pnlResumenSuperior != null)
            {
                _pnlResumenSuperior.BringToFront();
            }
            if (dgvAlumnos != null)
            {
                dgvAlumnos.BringToFront();
            }
            if (_lblRelojVivo != null)
            {
                _lblRelojVivo.BringToFront();
            }
            if (_lblFechaVivo != null)
            {
                _lblFechaVivo.BringToFront();
            }
        }

        private void ConfigurarTimerReloj()
        {
            _timerReloj.Interval = 1000;
            _timerReloj.Tick += TimerReloj_Tick;
            _timerReloj.Start();
        }

        private void ConfigurarEventos()
        {
            KeyPreview = true;
            KeyDown += FrmAlumnos_KeyDown;
            Resize += FrmAlumnos_Resize;
            FormClosed += FrmAlumnos_FormClosed;
            dgvAlumnos.CellClick += DgvAlumnos_CellClick;
        }

        private void TimerReloj_Tick(object sender, EventArgs e)
        {
            if (_lblRelojVivo != null && !_lblRelojVivo.IsDisposed)
            {
                _lblRelojVivo.Text = DateTime.Now.ToString("HH:mm:ss");
                _lblFechaVivo.Text = DateTime.Now.ToString("dd/MM/yyyy");
                AjustarTablaYElementos();
            }
        }

        private void FrmAlumnos_Resize(object sender, EventArgs e)
        {
            AjustarTablaYElementos();
            OrdenarCapas();
        }

        private void AjustarTablaYElementos()
        {
            if (_pnlPieBarra != null)
            {
                _pnlPieBarra.Width = Math.Max(0, ClientSize.Width);
                _pnlPieBarra.Location = new Point(0, Math.Max(0, ClientSize.Height - _pnlPieBarra.Height));
            }

            if (_lblRelojVivo != null && _lblFechaVivo != null)
            {
                int margenDerecho = 24;
                int baseInferior = ClientSize.Height - 10;
                _lblRelojVivo.Location = new Point(
                    Math.Max(16, ClientSize.Width - _lblRelojVivo.Width - margenDerecho),
                    Math.Max(16, baseInferior - _lblRelojVivo.Height - 14));

                _lblFechaVivo.Location = new Point(
                    Math.Max(16, ClientSize.Width - _lblFechaVivo.Width - margenDerecho),
                    Math.Max(16, baseInferior - 8));
            }

            if (dgvAlumnos != null)
            {
                int altoPie = _pnlPieBarra != null ? _pnlPieBarra.Height : 68;
                int margenDerechoTabla = 20;

                // Tabla ampliada hacia la izquierda dejando espacio limpio para el panel de registro
                int inicioTablaX = Math.Max(465, (int)(ClientSize.Width * 0.365));
                int anchoTabla = Math.Max(560, ClientSize.Width - inicioTablaX - margenDerechoTabla);

                int topKpi = 92;
                int altoKpi = _pnlResumenSuperior != null ? _pnlResumenSuperior.Height : 60;
                int separacionKpiTabla = 10;
                int topTabla = topKpi + altoKpi + separacionKpiTabla;
                int altoTabla = Math.Max(290, ClientSize.Height - altoPie - topTabla - 14);

                if (_pnlResumenSuperior != null)
                {
                    _pnlResumenSuperior.Location = new Point(inicioTablaX, topKpi);
                    _pnlResumenSuperior.Width = anchoTabla;
                }

                dgvAlumnos.Location = new Point(inicioTablaX, topTabla);
                dgvAlumnos.Size = new Size(anchoTabla, altoTabla);
            }
        }

        private void FrmAlumnos_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                LimpiarCampos();
            }
        }

        private void FrmAlumnos_FormClosed(object sender, FormClosedEventArgs e)
        {
            _timerReloj.Stop();
            _timerReloj.Dispose();

            if (_imagenOriginalFondo != null)
            {
                _imagenOriginalFondo.Dispose();
            }
            if (_imagenProcesadaFondo != null)
            {
                _imagenProcesadaFondo.Dispose();
            }

            _fuenteTitulo.Dispose();
            _fuenteLabel.Dispose();
            _fuenteInput.Dispose();
            _fuenteBoton.Dispose();
            _fuenteHeader.Dispose();
            _fuenteCelda.Dispose();
            _fuenteReloj.Dispose();
            _fuentePie.Dispose();
            _fuenteKpiValor.Dispose();
            _fuenteKpiTitulo.Dispose();
        }

        private void frmAlumnos_Load(object sender, EventArgs e)
        {
            try
            {
                AplicarEstiloModerno();
                AjustarTablaYElementos();
                OrdenarCapas();
                CargarGrid();
            }
            catch (Exception ex)
            {
                ManejarErrorCritico("Error al inicializar el modulo de alumnos.", ex);
            }
        }

        private void AplicarEstiloModerno()
        {
            BackColor = ColorFondoBase;
            AplicarEstiloContenedor(this);
            EstilizarDataGridView();
        }

        private void AplicarEstiloContenedor(Control contenedor)
        {
            foreach (Control c in contenedor.Controls)
            {
                if (c == pbFondo ||
                    c == _lblRelojVivo ||
                    c == _lblFechaVivo ||
                    c == _pnlResumenSuperior ||
                    c == _pnlPieBarra)
                {
                    continue;
                }

                if (c is Panel pnl)
                {
                    pnl.BackColor = Color.Transparent;
                    AplicarEstiloContenedor(pnl);
                }
                else if (c is GroupBox gb)
                {
                    gb.BackColor = Color.Transparent;
                    gb.ForeColor = ColorOro;
                    gb.Font = _fuenteLabel;
                    AplicarEstiloContenedor(gb);
                }
                else if (c is Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    if (lbl == lblEliminar)
                    {
                        lbl.ForeColor = ColorAgua;
                        lbl.Font = _fuenteLabel;
                    }
                    else if (lbl.Font.Size >= 13f)
                    {
                        lbl.ForeColor = ColorTexto;
                        lbl.Font = _fuenteTitulo;
                    }
                    else
                    {
                        lbl.ForeColor = ColorOro;
                        lbl.Font = _fuenteLabel;
                    }
                }
                else if (c is TextBox txt)
                {
                    txt.BackColor = ColorCampo;
                    txt.ForeColor = ColorTexto;
                    txt.Font = _fuenteInput;
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.BackColor = ColorCampo;
                    cmb.ForeColor = ColorTexto;
                    cmb.Font = _fuenteInput;
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.IntegralHeight = false;
                    cmb.DropDownHeight = 140;
                }
                else if (c is NumericUpDown nud)
                {
                    nud.BackColor = ColorCampo;
                    nud.ForeColor = ColorTexto;
                    nud.Font = _fuenteInput;
                    nud.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is CheckBox chk)
                {
                    chk.BackColor = Color.Transparent;
                    chk.ForeColor = ColorTexto;
                    chk.Font = _fuenteInput;
                    chk.FlatStyle = FlatStyle.Flat;
                }
                else if (c is Button btn)
                {
                    EstilizarBoton(btn);
                }
            }
        }

        private void EstilizarBoton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = _fuenteBoton;
            btn.Cursor = Cursors.Hand;
            if (btn.Height < 40)
            {
                btn.Height = 40;
            }

            bool esEliminar = btn == btnEliminar ||
                               btn.Text.IndexOf("eliminar", StringComparison.OrdinalIgnoreCase) >= 0;
            bool esSecundario = btn.Text.IndexOf("limpiar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                btn.Text.IndexOf("editar", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                btn.Text.IndexOf("cancelar", StringComparison.OrdinalIgnoreCase) >= 0;

            if (esEliminar)
            {
                btn.BackColor = ColorPeligro;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor = ColorPeligroHover;
                btn.FlatAppearance.MouseOverBackColor = ColorPeligroHover;
            }
            else if (esSecundario)
            {
                btn.BackColor = ColorPanelOscuro;
                btn.ForeColor = ColorTexto;
                btn.FlatAppearance.BorderColor = ColorOro;
                btn.FlatAppearance.MouseOverBackColor = ColorTarjeta;
            }
            else
            {
                btn.BackColor = ColorOro;
                btn.ForeColor = ColorFondoBase;
                btn.FlatAppearance.BorderColor = ColorOroBrillo;
                btn.FlatAppearance.MouseOverBackColor = ColorOroBrillo;
            }
        }

        private void EstilizarDataGridView()
        {
            dgvAlumnos.BackgroundColor = ColorCampo;
            dgvAlumnos.BorderStyle = BorderStyle.FixedSingle;
            dgvAlumnos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAlumnos.GridColor = ColorBordeSutil;
            dgvAlumnos.RowHeadersVisible = false;
            dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnos.MultiSelect = false;
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.AllowUserToResizeRows = false;
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvAlumnos.EnableHeadersVisualStyles = false;
            dgvAlumnos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvAlumnos.ColumnHeadersHeight = 44;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.BackColor = ColorPanelOscuro;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.ForeColor = ColorOro;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.Font = _fuenteHeader;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorPanelOscuro;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.SelectionForeColor = ColorOro;
            dgvAlumnos.ColumnHeadersDefaultCellStyle.Padding = new Padding(5, 2, 5, 2);

            dgvAlumnos.DefaultCellStyle.BackColor = ColorCampo;
            dgvAlumnos.DefaultCellStyle.ForeColor = ColorTexto;
            dgvAlumnos.DefaultCellStyle.Font = _fuenteCelda;
            dgvAlumnos.DefaultCellStyle.SelectionBackColor = ColorOro;
            dgvAlumnos.DefaultCellStyle.SelectionForeColor = ColorFondoBase;
            dgvAlumnos.DefaultCellStyle.Padding = new Padding(5, 5, 5, 5);

            dgvAlumnos.AlternatingRowsDefaultCellStyle.BackColor = ColorTarjeta;
            dgvAlumnos.AlternatingRowsDefaultCellStyle.ForeColor = ColorTexto;
            dgvAlumnos.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorOro;
            dgvAlumnos.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColorFondoBase;

            dgvAlumnos.RowTemplate.Height = 38;
        }

        private void frmAlumnos_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = ClientRectangle;
            if (rect.Width <= 0 || rect.Height <= 0)
            {
                return;
            }

            if (pbFondo == null || pbFondo.Image == null)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    rect,
                    ColorFondoBase,
                    ColorPanelOscuro,
                    90f))
                {
                    e.Graphics.FillRectangle(brush, rect);
                }
            }
        }

        private void ActualizarKpis()
        {
            if (_lblKpiTotal == null || _lblKpiPagos == null)
            {
                return;
            }

            int totalFilas = 0;
            int pagados = 0;

            foreach (DataGridViewRow row in dgvAlumnos.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }
                totalFilas++;

                object valPago = null;
                if (dgvAlumnos.Columns["pago_inscripcion"] != null)
                {
                    valPago = row.Cells["pago_inscripcion"].Value;
                }
                else if (dgvAlumnos.Columns["PagoInscripcion"] != null)
                {
                    valPago = row.Cells["PagoInscripcion"].Value;
                }

                if (valPago != null && valPago != DBNull.Value && Convert.ToBoolean(valPago))
                {
                    pagados++;
                }
            }

            _lblKpiTotal.Text = totalFilas.ToString();
            _lblKpiPagos.Text = pagados.ToString();
        }

        private void CargarGrid()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                dgvAlumnos.DataSource = null;
                dgvAlumnos.DataSource = _negocio.ObtenerAlumnos();

                FormatearColumnasGrid();
                ActualizarKpis();
            }
            catch (InvalidOperationException ex)
            {
                ManejarErrorValidacion(ex.Message);
            }
            catch (Exception ex)
            {
                ManejarErrorCritico("No se pudo cargar la lista de alumnos.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void FormatearColumnasGrid()
        {
            if (dgvAlumnos.Columns.Count == 0)
            {
                return;
            }

            foreach (DataGridViewColumn col in dgvAlumnos.Columns)
            {
                col.HeaderCell.Style.BackColor = ColorPanelOscuro;
                col.HeaderCell.Style.ForeColor = ColorOro;
                col.HeaderCell.Style.SelectionBackColor = ColorPanelOscuro;
                col.HeaderCell.Style.SelectionForeColor = ColorOro;
                col.FillWeight = 100;
            }

            if (dgvAlumnos.Columns["id"] != null)
            {
                dgvAlumnos.Columns["id"].Visible = false;
            }

            if (dgvAlumnos.Columns["nombre"] != null) dgvAlumnos.Columns["nombre"].FillWeight = 95;
            if (dgvAlumnos.Columns["apellido"] != null) dgvAlumnos.Columns["apellido"].FillWeight = 105;
            if (dgvAlumnos.Columns["edad"] != null)
            {
                dgvAlumnos.Columns["edad"].HeaderText = "Edad";
                dgvAlumnos.Columns["edad"].FillWeight = 55;
                dgvAlumnos.Columns["edad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dgvAlumnos.Columns["edad"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            if (dgvAlumnos.Columns["categoria"] != null)
            {
                dgvAlumnos.Columns["categoria"].HeaderText = "Categoría";
                dgvAlumnos.Columns["categoria"].FillWeight = 95;
            }
            if (dgvAlumnos.Columns["telefono"] != null)
            {
                dgvAlumnos.Columns["telefono"].HeaderText = "Teléfono";
                dgvAlumnos.Columns["telefono"].FillWeight = 115;
            }
            if (dgvAlumnos.Columns["correo"] != null)
            {
                dgvAlumnos.Columns["correo"].HeaderText = "Correo";
                dgvAlumnos.Columns["correo"].FillWeight = 145;
            }
            if (dgvAlumnos.Columns["fecha_inscripcion"] != null)
            {
                dgvAlumnos.Columns["fecha_inscripcion"].HeaderText = "Fecha";
                dgvAlumnos.Columns["fecha_inscripcion"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvAlumnos.Columns["fecha_inscripcion"].FillWeight = 95;
            }
            if (dgvAlumnos.Columns["pago_inscripcion"] != null)
            {
                dgvAlumnos.Columns["pago_inscripcion"].HeaderText = "Pago";
                dgvAlumnos.Columns["pago_inscripcion"].FillWeight = 60;
            }
        }

        private bool ValidarFormulario(out string mensajeError)
        {
            mensajeError = string.Empty;

            string nombre = txtNombre.Text.Trim();
            string apellido = txtApellido.Text.Trim();
            string categoria = cmbCategoria.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) || nombre.Length < 2)
            {
                mensajeError = "Ingresa un nombre valido (minimo 2 caracteres).";
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(apellido) || apellido.Length < 2)
            {
                mensajeError = "Ingresa un apellido valido (minimo 2 caracteres).";
                txtApellido.Focus();
                return false;
            }

            if (nudEdad.Value < nudEdad.Minimum || nudEdad.Value > nudEdad.Maximum)
            {
                mensajeError = "La edad debe estar entre " + nudEdad.Minimum + " y " + nudEdad.Maximum + " anos.";
                nudEdad.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(categoria))
            {
                mensajeError = "Selecciona o ingresa una categoria de natacion.";
                cmbCategoria.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(telefono) && !Regex.IsMatch(telefono, @"^[0-9+\-\s()]{7,20}$"))
            {
                mensajeError = "El formato del telefono no es valido.";
                txtTelefono.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(correo) && !Regex.IsMatch(correo, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                mensajeError = "El formato del correo electronico no es valido.";
                txtCorreo.Focus();
                return false;
            }

            return true;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!ValidarFormulario(out string mensajeError))
            {
                ManejarErrorValidacion(mensajeError);
                return;
            }

            try
            {
                btnGuardar.Enabled = false;
                Cursor = Cursors.WaitCursor;

                Alumno nuevoAlumno = new Alumno
                {
                    Nombre = txtNombre.Text.Trim(),
                    Apellido = txtApellido.Text.Trim(),
                    Edad = (int)nudEdad.Value,
                    Categoria = (CategoriaNatacion)Enum.Parse(typeof(CategoriaNatacion), cmbCategoria.Text.Trim()),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    FechaInscripcion = DateTime.Now,
                    PagoInscripcion = chkPago.Checked
                };

                bool guardado = _negocio.GuardarAlumno(nuevoAlumno);
                if (!guardado)
                {
                    ManejarErrorValidacion("No fue posible registrar al alumno. Verifica los datos e intenta nuevamente.");
                    return;
                }

                MessageBox.Show(
                    "Alumno registrado con exito.",
                    TituloApp,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarGrid();
                LimpiarCampos();
            }
            catch (ArgumentException ex)
            {
                ManejarErrorValidacion(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ManejarErrorValidacion(ex.Message);
            }
            catch (Exception ex)
            {
                ManejarErrorCritico("Ocurrio un error al guardar el alumno.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
                btnGuardar.Enabled = true;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombreCompleto = txtEliminarNombre.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreCompleto))
            {
                ManejarErrorValidacion("Escribe o selecciona de la tabla el nombre completo del alumno a eliminar.");
                txtEliminarNombre.Focus();
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "Seguro que deseas eliminar a \"" + nombreCompleto + "\"? Esta accion no se puede deshacer.",
                "Confirmar eliminacion - " + TituloApp,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                bool eliminado = _negocio.EliminarAlumno(nombreCompleto);
                if (!eliminado)
                {
                    ManejarErrorValidacion("No se encontro ningun alumno con ese nombre para eliminar.");
                    return;
                }

                MessageBox.Show(
                    "Alumno eliminado correctamente.",
                    TituloApp,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarGrid();
                txtEliminarNombre.Clear();
                if (_lblKpiSeleccion != null)
                {
                    _lblKpiSeleccion.Text = "Ninguno";
                }
            }
            catch (ArgumentException ex)
            {
                ManejarErrorValidacion(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ManejarErrorValidacion(ex.Message);
            }
            catch (Exception ex)
            {
                ManejarErrorCritico("Ocurrio un error al eliminar el alumno.", ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void DgvAlumnos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvAlumnos.CurrentRow == null)
            {
                return;
            }

            string nombre = dgvAlumnos.CurrentRow.Cells["Nombre"]?.Value?.ToString()?.Trim() ?? string.Empty;
            string apellido = dgvAlumnos.CurrentRow.Cells["Apellido"]?.Value?.ToString()?.Trim() ?? string.Empty;
            string completo = (nombre + " " + apellido).Trim();

            if (!string.IsNullOrEmpty(completo))
            {
                txtEliminarNombre.Text = completo;
                if (_lblKpiSeleccion != null)
                {
                    _lblKpiSeleccion.Text = completo;
                }
            }
        }

        private void ManejarErrorValidacion(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Revisa los datos - " + TituloApp,
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void ManejarErrorCritico(string mensajeUsuario, Exception ex)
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

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            nudEdad.Value = nudEdad.Minimum;
            cmbCategoria.SelectedIndex = -1;
            cmbCategoria.Text = string.Empty;
            txtTelefono.Clear();
            txtCorreo.Clear();
            chkPago.Checked = false;
            txtEliminarNombre.Clear();
            if (_lblKpiSeleccion != null)
            {
                _lblKpiSeleccion.Text = "Ninguno";
            }
        }
    }
}