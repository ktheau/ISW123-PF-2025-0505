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
using System.Net;
using System.Net.Mail;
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
            AjustarLayoutHorarios();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarLayoutHorarios();
        }

        private void AjustarLayoutHorarios()
        {
            if (dgvHorarios == null) return;

            int margenDerecho = 24;
            int margenInferior = 24;
            int inicioX = Math.Max(430, (int)(ClientSize.Width * 0.34));
            int inicioY = 24;
            int ancho = Math.Max(540, ClientSize.Width - inicioX - margenDerecho);
            int alto = Math.Max(360, ClientSize.Height - inicioY - margenInferior);

            dgvHorarios.Location = new Point(inicioX, inicioY);
            dgvHorarios.Size = new Size(ancho, alto);

            foreach (DataGridViewColumn col in dgvHorarios.Columns)
            {
                if (!col.Visible) continue;
                col.FillWeight = 100;
            }

            if (dgvHorarios.Columns["dia_semana"] != null) dgvHorarios.Columns["dia_semana"].FillWeight = 90;
            if (dgvHorarios.Columns["hora_inicio"] != null) dgvHorarios.Columns["hora_inicio"].FillWeight = 85;
            if (dgvHorarios.Columns["hora_fin"] != null) dgvHorarios.Columns["hora_fin"].FillWeight = 85;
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

            dgvHorarios.BackgroundColor = Color.FromArgb(15, 37, 66);
            dgvHorarios.BorderStyle = BorderStyle.None;
            dgvHorarios.GridColor = Color.FromArgb(25, 52, 88);
            dgvHorarios.RowHeadersVisible = false;
            dgvHorarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHorarios.AllowUserToAddRows = false;
            dgvHorarios.ReadOnly = true;
            dgvHorarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHorarios.EnableHeadersVisualStyles = false;
            dgvHorarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvHorarios.ColumnHeadersHeight = 44;
            dgvHorarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 37, 66);
            dgvHorarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(201, 163, 94);
            dgvHorarios.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 37, 66);
            dgvHorarios.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(201, 163, 94);
            dgvHorarios.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 10.5f, FontStyle.Bold);
            dgvHorarios.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 2, 8, 2);
            dgvHorarios.DefaultCellStyle.BackColor = Color.FromArgb(7, 20, 43);
            dgvHorarios.DefaultCellStyle.ForeColor = Color.White;
            dgvHorarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 163, 94);
            dgvHorarios.DefaultCellStyle.SelectionForeColor = Color.FromArgb(7, 20, 43);
            dgvHorarios.DefaultCellStyle.Font = new Font("Century Gothic", 10.5f, FontStyle.Regular);
            dgvHorarios.DefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
            dgvHorarios.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle(dgvHorarios.DefaultCellStyle)
            {
                BackColor = Color.FromArgb(11, 29, 55)
            };
            dgvHorarios.RowTemplate.Height = 38;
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
                AjustarLayoutHorarios();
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

                int idAlumno = (int)cmbAlumnos_h.SelectedValue;
                string nombreAlumno = cmbAlumnos_h.Text.Trim();
                string correoAlumno = ObtenerCorreoAlumno(idAlumno);

                Horario nuevoHorario = new Horario
                {
                    IdAlumno = idAlumno,
                    DiaSemana = cmbDia_h.SelectedItem.ToString(),
                    HoraInicio = dtpInicio.Value.TimeOfDay,
                    HoraFin = dtpFin.Value.TimeOfDay,
                    Categoria = cmbCategoria_h.SelectedItem.ToString()
                };

                if (_negocio.GuardarHorario(nuevoHorario))
                {
                    CargarGrid();

                    bool enviado = false;
                    if (!string.IsNullOrWhiteSpace(correoAlumno))
                    {
                        try
                        {
                            string html = ConstruirHtmlHorario(nombreAlumno);
                            EnviarCorreoHorario(correoAlumno, html);
                            enviado = true;
                        }
                        catch
                        {
                            enviado = false;
                        }
                    }

                    string mensaje = enviado
                        ? "Horario registrado y enviado por correo a " + correoAlumno + "."
                        : "Horario registrado con exito.";

                    MessageBox.Show(mensaje, "Aurora Club", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarCampos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string ObtenerCorreoAlumno(int idAlumno)
        {
            if (cmbAlumnos_h.DataSource is DataTable dt && dt.Columns.Contains("correo"))
            {
                DataRow[] filas = dt.Select("id = " + idAlumno);
                if (filas.Length > 0)
                {
                    return filas[0]["correo"]?.ToString()?.Trim() ?? string.Empty;
                }
            }
            return string.Empty;
        }

        private string ConstruirHtmlHorario(string nombreAlumno)
        {
            StringBuilder headers = new StringBuilder();
            foreach (DataGridViewColumn col in dgvHorarios.Columns)
            {
                if (!col.Visible) continue;
                headers.Append($"<th style='padding:11px 14px; background-color:#07142B; color:#C9A35E; text-align:left; font-size:12px; border-bottom:2px solid #C9A35E;'>{WebUtility.HtmlEncode(col.HeaderText.ToUpper())}</th>");
            }

            StringBuilder rows = new StringBuilder();
            int indiceVisible = 0;
            foreach (DataGridViewRow row in dgvHorarios.Rows)
            {
                if (row.IsNewRow) continue;

                string bgRow = indiceVisible % 2 == 0 ? "#122644" : "#0E1E36";
                rows.Append($"<tr style='background-color:{bgRow};'>");

                foreach (DataGridViewColumn col in dgvHorarios.Columns)
                {
                    if (!col.Visible) continue;
                    string valor = row.Cells[col.Index].Value?.ToString() ?? "";
                    rows.Append($"<td style='padding:10px 14px; color:#FFFFFF; font-size:12px; border-bottom:1px solid #1E3D6B;'>{WebUtility.HtmlEncode(valor)}</td>");
                }

                rows.Append("</tr>");
                indiceVisible++;
            }

            return $@"
<!DOCTYPE html>
<html>
<body style='margin:0; padding:24px; background-color:#07142B; font-family:Century Gothic, Arial, sans-serif;'>
    <div style='max-width:680px; margin:0 auto; background-color:#0F2542; border:1px solid #2A4F82; border-radius:8px; overflow:hidden;'>
        <div style='background-color:#07142B; padding:20px 24px; border-bottom:3px solid #C9A35E;'>
            <div style='color:#5CC2EE; font-size:11px; font-weight:bold; letter-spacing:1px;'>AURORA - CLUB DE NATACION</div>
            <h2 style='margin:6px 0 0 0; color:#C9A35E; font-size:20px;'>Horario Oficial de Entrenamientos</h2>
        </div>
        <div style='padding:22px 24px;'>
            <p style='margin:0 0 16px 0; color:#FFFFFF; font-size:13px;'>
                Hola <strong>{WebUtility.HtmlEncode(nombreAlumno)}</strong>, te compartimos el horario programado en el club:
            </p>
            <table style='width:100%; border-collapse:collapse; border-radius:6px; overflow:hidden;'>
                <thead><tr>{headers}</tr></thead>
                <tbody>{rows}</tbody>
            </table>
            <p style='margin:16px 0 0 0; color:#5CC2EE; font-size:12px; font-style:italic;'>
                Presentate con anticipacion y tu equipo completo para cada sesion.
            </p>
        </div>
        <div style='background-color:#07142B; padding:12px 24px; color:#9BB4D3; font-size:11px; text-align:center;'>
            Aurora Club - Natacion | Gestion de Horarios
        </div>
    </div>
</body>
</html>";
        }

        private void EnviarCorreoHorario(string correoDestino, string htmlBody)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress("TU_CORREO@gmail.com", "Aurora Club - Natacion");
                mail.To.Add(correoDestino);
                mail.Subject = "Horario de Natacion - Aurora Club";
                mail.Body = htmlBody;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("lexbridge.notificaciones@gmail.com", "aldk iudc mhwt hpke");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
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