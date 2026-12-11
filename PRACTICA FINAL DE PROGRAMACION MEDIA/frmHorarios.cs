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
    public partial class frmHorarios : Form
    {
        private readonly HorarioNegocio _negocio = new HorarioNegocio();

        public frmHorarios()
        {
            InitializeComponent();
        }

        private void frmHorarios_Load(object sender, EventArgs e)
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
                    dtp.Format = DateTimePickerFormat.Custom;
                    dtp.CustomFormat = "hh:mm tt";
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

            dgvHorarios.BackgroundColor = Color.FromArgb(7, 20, 43);
            dgvHorarios.BorderStyle = BorderStyle.None;
            dgvHorarios.GridColor = Color.FromArgb(15, 37, 66);
            dgvHorarios.RowHeadersVisible = false;
            dgvHorarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHorarios.AllowUserToAddRows = false;
            dgvHorarios.ReadOnly = true;
            dgvHorarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHorarios.EnableHeadersVisualStyles = false;
            dgvHorarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHorarios.ColumnHeadersHeight = 40;
            dgvHorarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 37, 66);
            dgvHorarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(201, 163, 94);
            dgvHorarios.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Bold);
            dgvHorarios.DefaultCellStyle.BackColor = Color.FromArgb(7, 20, 43);
            dgvHorarios.DefaultCellStyle.ForeColor = Color.White;
            dgvHorarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 163, 94);
            dgvHorarios.DefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 20, 43);
            dgvHorarios.DefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Regular);
            dgvHorarios.DefaultCellStyle.Padding = new Padding(5);
            dgvHorarios.RowTemplate.Height = 35;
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
                dgvHorarios.DataSource = _negocio.ObtenerHorarios();
                if (dgvHorarios.Columns["id"] != null) dgvHorarios.Columns["id"].Visible = false;
                if (dgvHorarios.Columns["dia_semana"] != null) dgvHorarios.Columns["dia_semana"].HeaderText = "Dia";
                if (dgvHorarios.Columns["hora_inicio"] != null) dgvHorarios.Columns["hora_inicio"].HeaderText = "Inicio";
                if (dgvHorarios.Columns["hora_fin"] != null) dgvHorarios.Columns["hora_fin"].HeaderText = "Fin";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar horarios: " + ex.Message);
            }
        }

        private void CargarComboAlumnos()
        {
            try
            {
                AlumnoDatos alumnoDatos = new AlumnoDatos();
                DataTable dt = alumnoDatos.ListarAlumnos();

                cmbAlumnos_h.DataSource = dt;
                cmbAlumnos_h.DisplayMember = "nombre";
                cmbAlumnos_h.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alumnos: " + ex.Message);
            }
        }

        private void btnGuardar_h_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAlumnos_h.SelectedValue == null || cmbDia_h.SelectedItem == null || cmbCategoria_h.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Aviso");
                    return;
                }

                Horario nuevoHorario = new Horario
                {
                    IdAlumno = (int)cmbAlumnos_h.SelectedValue,
                    DiaSemana = cmbDia_h.SelectedItem.ToString(),
                    HoraInicio = dtpInicio.Value.TimeOfDay,
                    HoraFin = dtpFin.Value.TimeOfDay,
                    Categoria = cmbCategoria_h.SelectedItem.ToString()
                };

                if (_negocio.GuardarHorario(nuevoHorario))
                {
                    MessageBox.Show("Horario registrado con exito.", "Aurora Club");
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
            cmbAlumnos_h.SelectedIndex = -1;
            cmbDia_h.SelectedIndex = -1;
            cmbCategoria_h.SelectedIndex = -1;
            dtpInicio.Value = DateTime.Now;
            dtpFin.Value = DateTime.Now;
        }
    }
}