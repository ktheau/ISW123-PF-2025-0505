namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmCompetencias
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
            lblNombreComp = new Label();
            lblFechaComp = new Label();
            lblLugar = new Label();
            lblCategocia_c = new Label();
            lblAlumno_c = new Label();
            lblEstilo = new Label();
            lblTiempo = new Label();
            txtNombreComp = new TextBox();
            dtpFechaComp = new DateTimePicker();
            txtLugar = new TextBox();
            cmbCategoriaComp = new ComboBox();
            cmbAlumno_c = new ComboBox();
            cmbEstilo = new ComboBox();
            dtpTiempo = new DateTimePicker();
            btnGuardar = new Button();
            lblPosicion = new Label();
            nudPosicion = new NumericUpDown();
            dgvResultados = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)nudPosicion).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // lblNombreComp
            // 
            lblNombreComp.AutoSize = true;
            lblNombreComp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblNombreComp.Location = new Point(24, 31);
            lblNombreComp.Name = "lblNombreComp";
            lblNombreComp.Size = new Size(120, 25);
            lblNombreComp.TabIndex = 0;
            lblNombreComp.Text = "Competencia:";
            // 
            // lblFechaComp
            // 
            lblFechaComp.AutoSize = true;
            lblFechaComp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblFechaComp.Location = new Point(24, 82);
            lblFechaComp.Name = "lblFechaComp";
            lblFechaComp.Size = new Size(192, 25);
            lblFechaComp.TabIndex = 1;
            lblFechaComp.Text = "Fecha de competencia:";
            // 
            // lblLugar
            // 
            lblLugar.AutoSize = true;
            lblLugar.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblLugar.Location = new Point(24, 137);
            lblLugar.Name = "lblLugar";
            lblLugar.Size = new Size(62, 25);
            lblLugar.TabIndex = 2;
            lblLugar.Text = "Lugar:";
            // 
            // lblCategocia_c
            // 
            lblCategocia_c.AutoSize = true;
            lblCategocia_c.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblCategocia_c.Location = new Point(24, 188);
            lblCategocia_c.Name = "lblCategocia_c";
            lblCategocia_c.Size = new Size(94, 25);
            lblCategocia_c.TabIndex = 3;
            lblCategocia_c.Text = "Categoria:";
            // 
            // lblAlumno_c
            // 
            lblAlumno_c.AutoSize = true;
            lblAlumno_c.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblAlumno_c.Location = new Point(24, 245);
            lblAlumno_c.Name = "lblAlumno_c";
            lblAlumno_c.Size = new Size(79, 25);
            lblAlumno_c.TabIndex = 4;
            lblAlumno_c.Text = "Alumno:";
            // 
            // lblEstilo
            // 
            lblEstilo.AutoSize = true;
            lblEstilo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblEstilo.Location = new Point(24, 304);
            lblEstilo.Name = "lblEstilo";
            lblEstilo.Size = new Size(183, 25);
            lblEstilo.TabIndex = 5;
            lblEstilo.Text = "Estilo de preferencia: ";
            // 
            // lblTiempo
            // 
            lblTiempo.AutoSize = true;
            lblTiempo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblTiempo.Location = new Point(24, 367);
            lblTiempo.Name = "lblTiempo";
            lblTiempo.Size = new Size(76, 25);
            lblTiempo.TabIndex = 6;
            lblTiempo.Text = "Tiempo:";
            // 
            // txtNombreComp
            // 
            txtNombreComp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            txtNombreComp.Location = new Point(150, 28);
            txtNombreComp.Name = "txtNombreComp";
            txtNombreComp.Size = new Size(125, 32);
            txtNombreComp.TabIndex = 7;
            txtNombreComp.TextChanged += txtNombreComp_TextChanged;
            // 
            // dtpFechaComp
            // 
            dtpFechaComp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            dtpFechaComp.Location = new Point(220, 82);
            dtpFechaComp.Name = "dtpFechaComp";
            dtpFechaComp.Size = new Size(340, 32);
            dtpFechaComp.TabIndex = 8;
            // 
            // txtLugar
            // 
            txtLugar.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            txtLugar.Location = new Point(106, 134);
            txtLugar.Name = "txtLugar";
            txtLugar.Size = new Size(125, 32);
            txtLugar.TabIndex = 9;
            // 
            // cmbCategoriaComp
            // 
            cmbCategoriaComp.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbCategoriaComp.FormattingEnabled = true;
            cmbCategoriaComp.Items.AddRange(new object[] { "Infantil", "Juvenil", "Mayor" });
            cmbCategoriaComp.Location = new Point(124, 185);
            cmbCategoriaComp.Name = "cmbCategoriaComp";
            cmbCategoriaComp.Size = new Size(151, 33);
            cmbCategoriaComp.TabIndex = 10;
            // 
            // cmbAlumno_c
            // 
            cmbAlumno_c.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbAlumno_c.FormattingEnabled = true;
            cmbAlumno_c.Location = new Point(109, 237);
            cmbAlumno_c.Name = "cmbAlumno_c";
            cmbAlumno_c.Size = new Size(151, 33);
            cmbAlumno_c.TabIndex = 11;
            // 
            // cmbEstilo
            // 
            cmbEstilo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbEstilo.FormattingEnabled = true;
            cmbEstilo.Items.AddRange(new object[] { "Libre", "Espalda", "Mariposa", "Pecho" });
            cmbEstilo.Location = new Point(213, 301);
            cmbEstilo.Name = "cmbEstilo";
            cmbEstilo.Size = new Size(151, 33);
            cmbEstilo.TabIndex = 12;
            // 
            // dtpTiempo
            // 
            dtpTiempo.CustomFormat = "mm:ss";
            dtpTiempo.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            dtpTiempo.Format = DateTimePickerFormat.Custom;
            dtpTiempo.Location = new Point(106, 367);
            dtpTiempo.Name = "dtpTiempo";
            dtpTiempo.Size = new Size(250, 32);
            dtpTiempo.TabIndex = 13;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            btnGuardar.Location = new Point(24, 462);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(208, 48);
            btnGuardar.TabIndex = 14;
            btnGuardar.Text = "Registrar participacion ";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // lblPosicion
            // 
            lblPosicion.AutoSize = true;
            lblPosicion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblPosicion.Location = new Point(24, 418);
            lblPosicion.Name = "lblPosicion";
            lblPosicion.Size = new Size(88, 25);
            lblPosicion.TabIndex = 15;
            lblPosicion.Text = "Posicion: ";
            // 
            // nudPosicion
            // 
            nudPosicion.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold | FontStyle.Italic);
            nudPosicion.Location = new Point(109, 416);
            nudPosicion.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudPosicion.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPosicion.Name = "nudPosicion";
            nudPosicion.Size = new Size(150, 32);
            nudPosicion.TabIndex = 16;
            nudPosicion.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // dgvResultados
            // 
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(601, 12);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.Size = new Size(737, 609);
            dgvResultados.TabIndex = 17;
            // 
            // frmCompetencias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1377, 651);
            Controls.Add(dgvResultados);
            Controls.Add(nudPosicion);
            Controls.Add(lblPosicion);
            Controls.Add(btnGuardar);
            Controls.Add(dtpTiempo);
            Controls.Add(cmbEstilo);
            Controls.Add(cmbAlumno_c);
            Controls.Add(cmbCategoriaComp);
            Controls.Add(txtLugar);
            Controls.Add(dtpFechaComp);
            Controls.Add(txtNombreComp);
            Controls.Add(lblTiempo);
            Controls.Add(lblEstilo);
            Controls.Add(lblAlumno_c);
            Controls.Add(lblCategocia_c);
            Controls.Add(lblLugar);
            Controls.Add(lblFechaComp);
            Controls.Add(lblNombreComp);
            Name = "frmCompetencias";
            Text = "frmCompetencias";
            Load += frmCompetencias_Load;
            ((System.ComponentModel.ISupportInitialize)nudPosicion).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombreComp;
        private Label lblFechaComp;
        private Label lblLugar;
        private Label lblCategocia_c;
        private Label lblAlumno_c;
        private Label lblEstilo;
        private Label lblTiempo;
        private TextBox txtNombreComp;
        private DateTimePicker dtpFechaComp;
        private TextBox txtLugar;
        private ComboBox cmbCategoriaComp;
        private ComboBox cmbAlumno_c;
        private ComboBox cmbEstilo;
        private DateTimePicker dtpTiempo;
        private Button btnGuardar;
        private Label lblPosicion;
        private NumericUpDown nudPosicion;
        private DataGridView dgvResultados;
    }
}