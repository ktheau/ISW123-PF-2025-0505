using ClubNatacion.Datos.Servicios;
using ClubNatacion.Entidades.Modelos;
using ClubNatacion.Negocios.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    public partial class frmCompetencias : Form
    {
        private readonly CompetenciaNegocio _negocio = new CompetenciaNegocio();
        private Panel _pnlPodio;
        private Label _lblFelicidades;

        public frmCompetencias()
        {
            InitializeComponent();
        }

        private void frmCompetencias_Load(object sender, EventArgs e)
        {
            AplicarEstiloModerno();
            CrearComponentesExtra();
            AjustarLayout();
            CargarGrid();
            CargarComboAlumnos();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarLayout();
        }

        private TimeSpan ParsearTiempo(object valor)
        {
            if (valor == null || valor == DBNull.Value)
                return TimeSpan.MaxValue;

            if (valor is TimeSpan ts)
                return ts;

            if (valor is DateTime dt)
                return dt.TimeOfDay;

            string texto = valor.ToString().Trim();
            if (TimeSpan.TryParse(texto, out TimeSpan parsed))
                return parsed;

            if (DateTime.TryParse(texto, out DateTime parsedDt))
                return parsedDt.TimeOfDay;

            return TimeSpan.MaxValue;
        }

        private void CrearComponentesExtra()
        {
            if (_lblFelicidades == null)
            {
                _lblFelicidades = new Label
                {
                    Text = "Felicidades a nuestros nadadores por su esfuerzo y dedicacion!",
                    Font = new Font("Century Gothic", 12f, FontStyle.Italic),
                    ForeColor = Color.FromArgb(92, 194, 238),
                    BackColor = Color.Transparent,
                    AutoSize = false,
                    Size = new Size(760, 32),
                    Location = new Point(450, 405)
                };
                this.Controls.Add(_lblFelicidades);
            }

            if (_pnlPodio == null)
            {
                _pnlPodio = new Panel
                {
                    Location = new Point(450, 445),
                    Size = new Size(760, 175),
                    BackColor = Color.FromArgb(15, 37, 66),
                    Padding = new Padding(16)
                };
                this.Controls.Add(_pnlPodio);
            }
        }

        private void AjustarLayout()
        {
            int leftMargin = 28;
            int labelWidth = 175;
            int inputX = leftMargin + labelWidth + 14;
            int inputWidth = 215;
            int startY = 28;
            int rowStep = 50;

            Control[] campos =
            {
                txtNombreComp,
                dtpFechaComp,
                txtLugar,
                cmbCategoriaComp,
                cmbAlumno_c,
                cmbEstilo,
                dtpTiempo,
                nudPosicion
            };

            var labelsDisponibles = this.Controls
                .OfType<Label>()
                .Where(l => l != _lblFelicidades)
                .OrderBy(l => l.Top)
                .ToList();

            for (int i = 0; i < campos.Length; i++)
            {
                int y = startY + (i * rowStep);
                Control campo = campos[i];
                if (campo == null) continue;

                Label lblCorrespondiente = i < labelsDisponibles.Count ? labelsDisponibles[i] : null;
                if (lblCorrespondiente != null)
                {
                    lblCorrespondiente.AutoSize = false;
                    lblCorrespondiente.Location = new Point(leftMargin, y);
                    lblCorrespondiente.Size = new Size(labelWidth, 32);
                    lblCorrespondiente.TextAlign = ContentAlignment.MiddleLeft;
                }

                Control target = campo.Parent is Panel p && p.Parent == this ? p : campo;
                target.Location = new Point(inputX, y);
                target.Width = inputWidth;
                if (target.Height < 32) target.Height = 32;
            }

            if (btnGuardar != null)
            {
                btnGuardar.Location = new Point(inputX, startY + (campos.Length * rowStep) + 4);
                btnGuardar.Size = new Size(inputWidth, 36);
            }

            int rightX = inputX + inputWidth + 32;
            int rightWidth = Math.Max(560, this.ClientSize.Width - rightX - 24);
            int altoPodio = 175;
            int altoFelicidades = 30;
            int gridHeight = Math.Max(260, this.ClientSize.Height - 28 - altoFelicidades - altoPodio - 36);

            dgvResultados.Location = new Point(rightX, 28);
            dgvResultados.Size = new Size(rightWidth, gridHeight);

            if (_lblFelicidades != null)
            {
                _lblFelicidades.Location = new Point(rightX, dgvResultados.Bottom + 10);
                _lblFelicidades.Size = new Size(rightWidth, altoFelicidades);
            }

            if (_pnlPodio != null)
            {
                _pnlPodio.Location = new Point(rightX, (_lblFelicidades?.Bottom ?? dgvResultados.Bottom + 40) + 6);
                _pnlPodio.Size = new Size(rightWidth, altoPodio);
            }
        }

        private void AplicarEstiloModerno()
        {
            this.BackColor = Color.FromArgb(7, 20, 43);

            foreach (Control c in this.Controls)
            {
                if (c == dgvResultados || c == _pnlPodio || c == _lblFelicidades)
                    continue;

                if (c is Label)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.FromArgb(201, 163, 94);
                    c.Font = new Font("Century Gothic", 10.5f, FontStyle.Bold);
                }
                else if (c is TextBox txt)
                {
                    HacerContenedorModerno(txt);
                }
                else if (c is ComboBox cmb)
                {
                    HacerContenedorModerno(cmb);
                }
                else if (c is NumericUpDown nud)
                {
                    HacerContenedorModerno(nud);
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(15, 37, 66);
                    dtp.CalendarForeColor = Color.White;
                    dtp.Font = new Font("Century Gothic", 10f, FontStyle.Regular);
                }
                else if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Century Gothic", 10.5f, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.BackColor = Color.FromArgb(201, 163, 94);
                    btn.ForeColor = Color.FromArgb(7, 20, 43);
                    btn.Height = 35;
                }
            }

            dgvResultados.BackgroundColor = Color.FromArgb(15, 37, 66);
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.GridColor = Color.FromArgb(25, 52, 88);
            dgvResultados.RowHeadersVisible = false;
            dgvResultados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultados.AllowUserToAddRows = false;
            dgvResultados.ReadOnly = true;
            dgvResultados.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResultados.EnableHeadersVisualStyles = false;
            dgvResultados.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvResultados.ColumnHeadersHeight = 40;
            dgvResultados.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 37, 66);
            dgvResultados.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(201, 163, 94);
            dgvResultados.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 37, 66);
            dgvResultados.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(201, 163, 94);
            dgvResultados.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10f, FontStyle.Bold);
            dgvResultados.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 2, 8, 2);
            dgvResultados.DefaultCellStyle.BackColor = Color.FromArgb(7, 20, 43);
            dgvResultados.DefaultCellStyle.ForeColor = Color.White;
            dgvResultados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 163, 94);
            dgvResultados.DefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 20, 43);
            dgvResultados.DefaultCellStyle.Font = new Font("Century Gothic", 10f, FontStyle.Regular);
            dgvResultados.DefaultCellStyle.Padding = new Padding(8, 3, 8, 3);
            dgvResultados.RowTemplate.Height = 34;
        }

        private void HacerContenedorModerno(Control control)
        {
            if (control.Parent is Panel existingPanel && existingPanel.Parent == this)
                return;

            control.BackColor = Color.FromArgb(15, 37, 66);
            control.ForeColor = Color.White;
            control.Font = new Font("Century Gothic", 10f, FontStyle.Regular);

            if (control is TextBox txt) txt.BorderStyle = BorderStyle.None;
            if (control is ComboBox cmb) cmb.FlatStyle = FlatStyle.Flat;
            if (control is NumericUpDown nud) nud.BorderStyle = BorderStyle.None;

            int padX = 7;
            int padY = 5;

            Panel contenedor = new Panel
            {
                BackColor = Color.FromArgb(15, 37, 66),
                Location = new Point(control.Location.X - padX, control.Location.Y - padY),
                Size = new Size(control.Width + (padX * 2), control.Height + (padY * 2))
            };

            this.Controls.Add(contenedor);
            contenedor.Controls.Add(control);
            control.Location = new Point(padX, padY);
            control.Width = contenedor.Width - (padX * 2);
            contenedor.BringToFront();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(7, 20, 43),
                Color.FromArgb(15, 37, 66),
                90f))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void CargarGrid()
        {
            try
            {
                DataTable dtResultados = _negocio.ObtenerResultados();
                dgvResultados.DataSource = dtResultados;

                foreach (DataGridViewColumn col in dgvResultados.Columns)
                {
                    col.HeaderCell.Style.BackColor = Color.FromArgb(15, 37, 66);
                    col.HeaderCell.Style.ForeColor = Color.FromArgb(201, 163, 94);
                    col.HeaderCell.Style.SelectionBackColor = Color.FromArgb(15, 37, 66);
                    col.HeaderCell.Style.SelectionForeColor = Color.FromArgb(201, 163, 94);
                }

                if (dgvResultados.Columns["id"] != null) dgvResultados.Columns["id"].Visible = false;
                if (dgvResultados.Columns["id_competencia"] != null) dgvResultados.Columns["id_competencia"].Visible = false;
                if (dgvResultados.Columns["id_alumno"] != null) dgvResultados.Columns["id_alumno"].Visible = false;

                if (dgvResultados.Columns["Competencia"] != null) dgvResultados.Columns["Competencia"].FillWeight = 135;
                if (dgvResultados.Columns["Alumno"] != null) dgvResultados.Columns["Alumno"].FillWeight = 115;
                if (dgvResultados.Columns["estilo"] != null) dgvResultados.Columns["estilo"].FillWeight = 85;
                if (dgvResultados.Columns["tiempo"] != null) dgvResultados.Columns["tiempo"].FillWeight = 85;
                if (dgvResultados.Columns["posicion"] != null) dgvResultados.Columns["posicion"].FillWeight = 75;

                ActualizarPodio(dtResultados);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar resultados: " + ex.Message);
            }
        }

        private void ActualizarPodio(DataTable dt)
        {
            if (_pnlPodio == null) return;
            _pnlPodio.Controls.Clear();

            if (dt == null || dt.Rows.Count == 0)
            {
                if (_lblFelicidades != null)
                    _lblFelicidades.Text = "Felicidades a nuestros nadadores por su esfuerzo y dedicacion!";
                return;
            }

            var mejores = dt.AsEnumerable()
                            .Where(row => row["tiempo"] != DBNull.Value)
                            .OrderBy(row => ParsearTiempo(row["tiempo"]))
                            .GroupBy(row => row["Alumno"]?.ToString()?.Trim() ?? "")
                            .Select(g => g.First())
                            .Take(3)
                            .ToList();

            if (_lblFelicidades != null && mejores.Count > 0)
            {
                string ganador = mejores[0]["Alumno"].ToString();
                string mejorTiempo = mejores[0]["tiempo"].ToString();
                _lblFelicidades.Text = $"Felicidades a {ganador} por liderar el podio con {mejorTiempo}!";
            }

            Label lblEncabezadoPodio = new Label
            {
                Text = "PODIO OFICIAL - MEJORES TIEMPOS",
                Font = new Font("Century Gothic", 10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(92, 194, 238),
                BackColor = Color.Transparent,
                Location = new Point(18, 12),
                AutoSize = true
            };
            _pnlPodio.Controls.Add(lblEncabezadoPodio);

            string[] posiciones = { "1er Lugar", "2do Lugar", "3er Lugar" };
            Color[] colores =
            {
                Color.FromArgb(201, 163, 94),
                Color.FromArgb(192, 192, 192),
                Color.FromArgb(205, 127, 50)
            };

            for (int i = 0; i < mejores.Count; i++)
            {
                var fila = mejores[i];
                int y = 42 + (i * 40);
                string competencia = dt.Columns.Contains("Competencia") ? fila["Competencia"]?.ToString() ?? "" : "";
                string estilo = dt.Columns.Contains("estilo") ? fila["estilo"]?.ToString() ?? "" : "";

                Label lblPuesto = new Label
                {
                    Text = posiciones[i],
                    Font = new Font("Century Gothic", 11f, FontStyle.Bold),
                    ForeColor = colores[i],
                    BackColor = Color.Transparent,
                    Location = new Point(18, y),
                    Size = new Size(115, 26)
                };

                Label lblInfo = new Label
                {
                    Text = $"{fila["Alumno"]}  -  {fila["tiempo"]}  ({estilo} | {competencia})",
                    Font = new Font("Century Gothic", 10.5f, FontStyle.Regular),
                    ForeColor = Color.White,
                    BackColor = Color.Transparent,
                    Location = new Point(138, y),
                    Size = new Size(Math.Max(300, _pnlPodio.Width - 155), 26)
                };

                _pnlPodio.Controls.Add(lblPuesto);
                _pnlPodio.Controls.Add(lblInfo);
            }

            _pnlPodio.Refresh();
        }

        private void CargarComboAlumnos()
        {
            try
            {
                AlumnoDatos alumnoDatos = new AlumnoDatos();
                DataTable dt = alumnoDatos.ListarAlumnos();

                cmbAlumno_c.DataSource = dt;
                cmbAlumno_c.DisplayMember = "nombre";
                cmbAlumno_c.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alumnos: " + ex.Message);
            }
        }

        private string ObtenerCorreoAlumno(int idAlumno)
        {
            if (cmbAlumno_c.DataSource is DataTable dtAlumnos && dtAlumnos.Columns.Contains("correo"))
            {
                DataRow[] filas = dtAlumnos.Select("id = " + idAlumno);
                if (filas.Length > 0)
                {
                    return filas[0]["correo"]?.ToString()?.Trim() ?? string.Empty;
                }
            }
            return string.Empty;
        }

        private bool VerificarYNotificarPodio(
            string nombreAlumno,
            string correoAlumno,
            string competencia,
            string estilo,
            TimeSpan tiempo)
        {
            if (string.IsNullOrWhiteSpace(correoAlumno)) return false;

            DataTable dt = dgvResultados.DataSource as DataTable;
            if (dt == null || dt.Rows.Count == 0) return false;

            var top3 = dt.AsEnumerable()
                         .Where(row => row["tiempo"] != DBNull.Value)
                         .OrderBy(row => ParsearTiempo(row["tiempo"]))
                         .GroupBy(row => row["Alumno"]?.ToString()?.Trim() ?? "")
                         .Select(g => g.First())
                         .Take(3)
                         .ToList();

            string[] puestosTexto = { "1er Lugar (Oro)", "2do Lugar (Plata)", "3er Lugar (Bronce)" };

            for (int i = 0; i < top3.Count; i++)
            {
                string alumnoEnPodio = top3[i]["Alumno"]?.ToString()?.Trim() ?? string.Empty;

                if (alumnoEnPodio.Equals(nombreAlumno.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return _negocio.EnviarFelicitacionPodio(
                        nombreAlumno,
                        correoAlumno,
                        puestosTexto[i],
                        competencia,
                        estilo,
                        tiempo
                    );
                }
            }

            return false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAlumno_c.SelectedValue == null || string.IsNullOrWhiteSpace(txtNombreComp.Text))
                {
                    MessageBox.Show("Complete los datos de la competencia y el alumno.", "Aviso");
                    return;
                }

                int idAlumno = (int)cmbAlumno_c.SelectedValue;
                string nombreAlumno = cmbAlumno_c.Text;
                string nombreCompetencia = txtNombreComp.Text.Trim();
                string estilo = cmbEstilo.SelectedItem?.ToString() ?? "libre";
                TimeSpan tiempoRegistrado = dtpTiempo.Value.TimeOfDay;

                Competencia nuevaComp = new Competencia
                {
                    Nombre = nombreCompetencia,
                    Fecha = dtpFechaComp.Value,
                    Lugar = txtLugar.Text.Trim(),
                    Categoria = cmbCategoriaComp.SelectedItem?.ToString() ?? "general"
                };

                Resultado nuevoRes = new Resultado
                {
                    IdAlumno = idAlumno,
                    Estilo = estilo,
                    Tiempo = tiempoRegistrado,
                    Posicion = (int)nudPosicion.Value
                };

                string correoAlumno = ObtenerCorreoAlumno(idAlumno);

                if (_negocio.RegistrarParticipacion(nuevaComp, nuevoRes, nombreAlumno, correoAlumno))
                {
                    CargarGrid();

                    bool entroAlPodio = VerificarYNotificarPodio(
                        nombreAlumno,
                        correoAlumno,
                        nombreCompetencia,
                        estilo,
                        tiempoRegistrado
                    );

                    string mensaje = entroAlPodio
                        ? $"Participacion registrada. {nombreAlumno} entro al podio y se envio su correo de felicitacion!"
                        : "Participacion registrada correctamente.";

                    MessageBox.Show(mensaje, "Aurora Club", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LimpiarCampos()
        {
            txtNombreComp.Clear();
            txtLugar.Clear();
            cmbAlumno_c.SelectedIndex = -1;
            cmbEstilo.SelectedIndex = -1;
            cmbCategoriaComp.SelectedIndex = -1;
            nudPosicion.Value = 1;
            dtpFechaComp.Value = DateTime.Now;
        }

        private void txtNombreComp_TextChanged(object sender, EventArgs e)
        {
        }
    }
}