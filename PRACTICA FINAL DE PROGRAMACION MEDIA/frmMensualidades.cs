using ClubNatacion.Datos.Servicios;
using ClubNatacion.Entidades.Modelos;
using ClubNatacion.Entidades.Utilidades;
using ClubNatacion.Negocios.Utilidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    public partial class frmMensualidades : Form
    {
        private readonly MensualidadNegocio _negocio = new MensualidadNegocio();

        public frmMensualidades()
        {
            InitializeComponent();
        }

        private void frmMensualidades_Load(object sender, EventArgs e)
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

            dgvMensualidades.BackgroundColor = Color.FromArgb(7, 20, 43);
            dgvMensualidades.BorderStyle = BorderStyle.None;
            dgvMensualidades.GridColor = Color.FromArgb(15, 37, 66);
            dgvMensualidades.RowHeadersVisible = false;
            dgvMensualidades.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMensualidades.AllowUserToAddRows = false;
            dgvMensualidades.ReadOnly = true;
            dgvMensualidades.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMensualidades.EnableHeadersVisualStyles = false;
            dgvMensualidades.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvMensualidades.ColumnHeadersHeight = 40;
            dgvMensualidades.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 37, 66);
            dgvMensualidades.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(201, 163, 94);
            dgvMensualidades.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Bold);
            dgvMensualidades.DefaultCellStyle.BackColor = Color.FromArgb(7, 20, 43);
            dgvMensualidades.DefaultCellStyle.ForeColor = Color.White;
            dgvMensualidades.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 163, 94);
            dgvMensualidades.DefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 20, 43);
            dgvMensualidades.DefaultCellStyle.Font = new Font("Century Gothic", 10, FontStyle.Regular);
            dgvMensualidades.DefaultCellStyle.Padding = new Padding(5);
            dgvMensualidades.RowTemplate.Height = 35;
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
                dgvMensualidades.DataSource = _negocio.ObtenerMensualidades();
                if (dgvMensualidades.Columns["id"] != null) dgvMensualidades.Columns["id"].Visible = false;
                if (dgvMensualidades.Columns["anio"] != null) dgvMensualidades.Columns["anio"].HeaderText = "Año";
                if (dgvMensualidades.Columns["fecha_pago"] != null) dgvMensualidades.Columns["fecha_pago"].HeaderText = "Fecha Pago";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar mensualidades: " + ex.Message);
            }
        }

        private void CargarComboAlumnos()
        {
            try
            {
                AlumnoDatos alumnoDatos = new AlumnoDatos();
                DataTable dt = alumnoDatos.ListarAlumnos();

                cmbAlumnos_m.DataSource = dt;
                cmbAlumnos_m.DisplayMember = "nombre";
                cmbAlumnos_m.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar alumnos: " + ex.Message);
            }
        }

        private void btnRegistrarPago_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbAlumnos_m.SelectedValue == null || cmbMes.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, seleccione un alumno y un mes.", "Aviso");
                    return;
                }

                Mensualidad nuevaMensualidad = new Mensualidad
                {
                    IdAlumno = (int)cmbAlumnos_m.SelectedValue,
                    Mes = cmbMes.SelectedItem.ToString(),
                    Anio = (int)nudAnio.Value,
                    Monto = nudMonto.Value
                };

                string nombreAlumno = cmbAlumnos_m.Text;
                string correoAlumno = string.Empty;

                DataTable dtAlumnos = (DataTable)cmbAlumnos_m.DataSource;
                DataRow[] filas = dtAlumnos.Select("id = " + cmbAlumnos_m.SelectedValue);
                if (filas.Length > 0 && dtAlumnos.Columns.Contains("correo"))
                {
                    correoAlumno = filas[0]["correo"].ToString();
                }

                var confirmacion = MessageBox.Show(
                    $"Confirma el pago de la mensualidad de {nombreAlumno} por el monto de ${nudMonto.Value}?",
                    "Confirmar Pago",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmacion == DialogResult.Yes)
                {
                    if (_negocio.RegistrarPago(nuevaMensualidad, nombreAlumno, correoAlumno))
                    {
                        MessageBox.Show("Pago registrado y recibo enviado por correo.", "Aurora Club");
                        CargarGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvMensualidades_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnReporte_Click(object sender, EventArgs e)
        {

            try
            {
                var atributo = (EntidadNatacionAttribute)Attribute.GetCustomAttribute(typeof(Mensualidad), typeof(EntidadNatacionAttribute));
                string nombreModulo = atributo != null ? atributo.NombreModulo : "Mensualidades";

                StringBuilder sb = new StringBuilder();
                CultureInfo culturaDo = new CultureInfo("es-DO");
                string fechaActual = DateTime.Now.ToString("dddd, dd 'de' MMMM 'de' yyyy", culturaDo);

                sb.AppendLine($"REPORTE DE {nombreModulo.ToUpper()}");
                sb.AppendLine();
                sb.AppendLine($"Generado el: {fechaActual}");
                sb.AppendLine();
                sb.AppendLine(string.Format("{0,-22} | {1,-12} | {2,-12} | {3,-12}", "Alumno", "Mes", "Monto", "Estado"));
                sb.AppendLine();

                DataTable listaMensualidades = _negocio.ObtenerMensualidades();
                decimal totalIngresos = 0;

                foreach (DataRow row in listaMensualidades.Rows)
                {
                    string alumno = row["Alumno"].ToString();
                    string mes = row["mes"].ToString();
                    decimal monto = Convert.ToDecimal(row["monto"]);
                    string estado = row["estado"].ToString();

                    if (estado.ToLower() == "pagado")
                    {
                        totalIngresos += monto;
                    }

                    string montoFormateado = monto.ToString("C", culturaDo);

                    sb.AppendLine(string.Format("{0,-22} | {1,-12} | {2,-12} | {3,-12}",
                        alumno.Recortar(20), mes, montoFormateado, estado.ToTitleCaseCustom()));
                }

                sb.AppendLine();
                sb.AppendLine($"TOTAL INGRESOS (PAGADOS): {totalIngresos.ToString("C", culturaDo)}");

                rtbReportes.BackColor = Color.FromArgb(15, 37, 66);
                rtbReportes.ForeColor = Color.White;
                rtbReportes.BorderStyle = BorderStyle.None;
                rtbReportes.Font = new Font("Consolas", 10);

                rtbReportes.Text = sb.ToString();
                rtbReportes.Visible = true;
                rtbReportes.BringToFront();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al generar reporte: " + ex.Message);
            }
        }
    }
}

