namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmMensualidades
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblAlumno_m = new Label();
            lblMes = new Label();
            lblAnio_m = new Label();
            lblMonto = new Label();
            btnRegistrarPago = new Button();
            dgvMensualidades = new DataGridView();
            nudAnio = new NumericUpDown();
            nudMonto = new NumericUpDown();
            cmbMes = new ComboBox();
            cmbAlumnos_m = new ComboBox();
            btnReporte = new Button();
            rtbReportes = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)dgvMensualidades).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudMonto).BeginInit();
            SuspendLayout();
            // 
            // lblAlumno_m
            // 
            lblAlumno_m.AutoSize = true;
            lblAlumno_m.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblAlumno_m.Location = new Point(21, 40);
            lblAlumno_m.Name = "lblAlumno_m";
            lblAlumno_m.Size = new Size(79, 25);
            lblAlumno_m.TabIndex = 0;
            lblAlumno_m.Text = "Alumno:";
            // 
            // lblMes
            // 
            lblMes.AutoSize = true;
            lblMes.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblMes.Location = new Point(21, 91);
            lblMes.Name = "lblMes";
            lblMes.Size = new Size(48, 25);
            lblMes.TabIndex = 1;
            lblMes.Text = "Mes:";
            // 
            // lblAnio_m
            // 
            lblAnio_m.AutoSize = true;
            lblAnio_m.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblAnio_m.Location = new Point(21, 138);
            lblAnio_m.Name = "lblAnio_m";
            lblAnio_m.Size = new Size(48, 25);
            lblAnio_m.TabIndex = 2;
            lblAnio_m.Text = "Año:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblMonto.Location = new Point(21, 181);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(67, 25);
            lblMonto.TabIndex = 3;
            lblMonto.Text = "Monto:";
            // 
            // btnRegistrarPago
            // 
            btnRegistrarPago.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            btnRegistrarPago.Location = new Point(21, 243);
            btnRegistrarPago.Name = "btnRegistrarPago";
            btnRegistrarPago.Size = new Size(166, 38);
            btnRegistrarPago.TabIndex = 4;
            btnRegistrarPago.Text = "Registrar pago";
            btnRegistrarPago.UseVisualStyleBackColor = true;
            btnRegistrarPago.Click += btnRegistrarPago_Click;
            // 
            // dgvMensualidades
            // 
            dgvMensualidades.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMensualidades.Location = new Point(332, 12);
            dgvMensualidades.Name = "dgvMensualidades";
            dgvMensualidades.RowHeadersWidth = 51;
            dgvMensualidades.Size = new Size(629, 528);
            dgvMensualidades.TabIndex = 5;
            dgvMensualidades.CellContentClick += dgvMensualidades_CellContentClick;
            // 
            // nudAnio
            // 
            nudAnio.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            nudAnio.Location = new Point(107, 138);
            nudAnio.Maximum = new decimal(new int[] { 2100, 0, 0, 0 });
            nudAnio.Minimum = new decimal(new int[] { 2020, 0, 0, 0 });
            nudAnio.Name = "nudAnio";
            nudAnio.Size = new Size(150, 32);
            nudAnio.TabIndex = 6;
            nudAnio.Value = new decimal(new int[] { 2024, 0, 0, 0 });
            // 
            // nudMonto
            // 
            nudMonto.DecimalPlaces = 2;
            nudMonto.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            nudMonto.Location = new Point(107, 179);
            nudMonto.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudMonto.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudMonto.Name = "nudMonto";
            nudMonto.Size = new Size(150, 32);
            nudMonto.TabIndex = 7;
            nudMonto.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // cmbMes
            // 
            cmbMes.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbMes.FormattingEnabled = true;
            cmbMes.Items.AddRange(new object[] { "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio", "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre" });
            cmbMes.Location = new Point(106, 83);
            cmbMes.Name = "cmbMes";
            cmbMes.Size = new Size(151, 33);
            cmbMes.TabIndex = 8;
            // 
            // cmbAlumnos_m
            // 
            cmbAlumnos_m.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbAlumnos_m.FormattingEnabled = true;
            cmbAlumnos_m.Location = new Point(106, 40);
            cmbAlumnos_m.Name = "cmbAlumnos_m";
            cmbAlumnos_m.Size = new Size(151, 33);
            cmbAlumnos_m.TabIndex = 9;
            // 
            // btnReporte
            // 
            btnReporte.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            btnReporte.Location = new Point(21, 322);
            btnReporte.Name = "btnReporte";
            btnReporte.Size = new Size(166, 38);
            btnReporte.TabIndex = 10;
            btnReporte.Text = "Generar reporte";
            btnReporte.UseVisualStyleBackColor = true;
            btnReporte.Click += btnReporte_Click;
            // 
            // rtbReportes
            // 
            rtbReportes.BackColor = Color.FromArgb(15, 37, 66);
            rtbReportes.Location = new Point(1006, 12);
            rtbReportes.Name = "rtbReportes";
            rtbReportes.Size = new Size(564, 528);
            rtbReportes.TabIndex = 11;
            rtbReportes.Text = "";
            // 
            // frmMensualidades
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 620);
            Controls.Add(rtbReportes);
            Controls.Add(btnReporte);
            Controls.Add(cmbAlumnos_m);
            Controls.Add(cmbMes);
            Controls.Add(nudMonto);
            Controls.Add(nudAnio);
            Controls.Add(dgvMensualidades);
            Controls.Add(btnRegistrarPago);
            Controls.Add(lblMonto);
            Controls.Add(lblAnio_m);
            Controls.Add(lblMes);
            Controls.Add(lblAlumno_m);
            Name = "frmMensualidades";
            Text = "frmMensualidades";
            Load += frmMensualidades_Load;
            ((System.ComponentModel.ISupportInitialize)dgvMensualidades).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudAnio).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudMonto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAlumno_m;
        private Label lblMes;
        private Label lblAnio_m;
        private Label lblMonto;
        private Button btnRegistrarPago;
        private DataGridView dgvMensualidades;
        private NumericUpDown nudAnio;
        private NumericUpDown nudMonto;
        private ComboBox cmbMes;
        private ComboBox cmbAlumnos_m;
        private Button btnReporte;
        private RichTextBox rtbReportes;
    }
}