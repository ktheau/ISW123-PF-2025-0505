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

        public frmCompetencias()
        {
            InitializeComponent();
        }

        private void frmCompetencias_Load(object sender, EventArgs e)
        {
            AplicarEstiloModerno();
            CargarGrid();
            CargarComboAlumnos();
        }

        private void AplicarEstiloModerno()
        {
            this.BackColor = Color.FromArgb(7, 20, 43);

            foreach (Control c in this.Controls)
            {
                if (c is Label)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = Color.FromArgb(201, 163, 94);
                    c.Font = new Font("Century Gothic", 11, FontStyle.Bold);
                }
                else if (c is TextBox txt)
                {
                    txt.BackColor = Color.FromArgb(15, 37, 66);
                    txt.ForeColor = Color.White;
                    txt.Font = new Font("Century Gothic", 11, FontStyle.Regular);
                    txt.BorderStyle = BorderStyle.None;
                }
                else if (c is ComboBox cmb)
                {
                    cmb.BackColor = Color.FromArgb(15, 37, 66);
                    cmb.ForeColor = Color.White;
                    cmb.Font = new Font("Century Gothic", 11, FontStyle.Regular);
                    cmb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is DateTimePicker dtp)
                {
                    dtp.CalendarMonthBackground = Color.FromArgb(15, 37, 66);
                    dtp.CalendarForeColor = Color.White;
                    dtp.Font = new Font("Century Gothic", 11, FontStyle.Regular);
                }
                else if (c is NumericUpDown nud)
                {
                    nud.BackColor = Color.FromArgb(15, 37, 66);
                    nud.ForeColor = Color.White;
                    nud.Font = new Font("Century Gothic", 11, FontStyle.Regular);
                    nud.BorderStyle = BorderStyle.None;
                }
                else if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Century Gothic", 11, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.BackColor = Color.FromArgb(201, 163, 94);
                    btn.ForeColor = Color.FromArgb(7, 20, 43);
                }
            }

            dgvResultados.BackgroundColor = Color.FromArgb(7, 20, 43);
            dgvResultados.BorderStyle = BorderStyle.None;
            dgvResultados.GridColor = Color.FromArgb(15, 37, 66);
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
            dgvResultados.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Bold);
            dgvResultados.DefaultCellStyle.BackColor = Color.FromArgb(7, 20, 43);
            dgvResultados.DefaultCellStyle.ForeColor = Color.White;
            dgvResultados.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 163, 94);
            dgvResultados.DefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 20, 43);
            dgvResultados.DefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Regular);
            dgvResultados.DefaultCellStyle.Padding = new Padding(5);
            dgvResultados.RowTemplate.Height = 35;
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
                dgvResultados.DataSource = _negocio.ObtenerResultados();
                if (dgvResultados.Columns["id"] != null) dgvResultados.Columns["id"].Visible = false;
                if (dgvResultados.Columns["id_competencia"] != null) dgvResultados.Columns["id_competencia"].Visible = false;
                if (dgvResultados.Columns["id_alumno"] != null) dgvResultados.Columns["id_alumno"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar resultados: " + ex.Message);
            }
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAlumno_c.SelectedValue == null || string.IsNullOrWhiteSpace(txtNombreComp.Text))
                {
                    MessageBox.Show("Complete los datos de la competencia y el alumno.", "Aviso");
                    return;
                }

                Competencia nuevaComp = new Competencia
                {
                    Nombre = txtNombreComp.Text.Trim(),
                    Fecha = dtpFechaComp.Value,
                    Lugar = txtLugar.Text.Trim(),
                    Categoria = cmbCategoriaComp.SelectedItem?.ToString() ?? "general"
                };

                Resultado nuevoRes = new Resultado
                {
                    IdAlumno = (int)cmbAlumno_c.SelectedValue,
                    Estilo = cmbEstilo.SelectedItem?.ToString() ?? "libre",
                    Tiempo = dtpTiempo.Value.TimeOfDay,
                    Posicion = (int)nudPosicion.Value
                };

                string nombreAlumno = cmbAlumno_c.Text;
                string correoAlumno = string.Empty;

                DataTable dtAlumnos = (DataTable)cmbAlumno_c.DataSource;
                DataRow[] filas = dtAlumnos.Select("id = " + cmbAlumno_c.SelectedValue);
                if (filas.Length > 0 && dtAlumnos.Columns.Contains("correo"))
                {
                    correoAlumno = filas[0]["correo"].ToString();
                }

                if (_negocio.RegistrarParticipacion(nuevaComp, nuevoRes, nombreAlumno, correoAlumno))
                {
                    MessageBox.Show("Participacion registrada y correo enviado.", "Aurora Club");
                    CargarGrid();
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