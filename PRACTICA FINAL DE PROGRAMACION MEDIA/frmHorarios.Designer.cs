namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmHorarios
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
            cmbAlumnos_h = new ComboBox();
            lblAlumno_h = new Label();
            lblDia_h = new Label();
            cmbDia_h = new ComboBox();
            dtpInicio = new DateTimePicker();
            lblInicio_h = new Label();
            lblFin_h = new Label();
            dtpFin = new DateTimePicker();
            cmbCategoria_h = new ComboBox();
            lblCategoria_h = new Label();
            btnGuardar_h = new Button();
            dgvHorarios = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).BeginInit();
            SuspendLayout();
            // 
            // cmbAlumnos_h
            // 
            cmbAlumnos_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbAlumnos_h.FormattingEnabled = true;
            cmbAlumnos_h.Location = new Point(113, 36);
            cmbAlumnos_h.Name = "cmbAlumnos_h";
            cmbAlumnos_h.Size = new Size(151, 30);
            cmbAlumnos_h.TabIndex = 0;
            // 
            // lblAlumno_h
            // 
            lblAlumno_h.AutoSize = true;
            lblAlumno_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblAlumno_h.Location = new Point(25, 39);
            lblAlumno_h.Name = "lblAlumno_h";
            lblAlumno_h.Size = new Size(82, 22);
            lblAlumno_h.TabIndex = 1;
            lblAlumno_h.Text = "Alumno:";
            // 
            // lblDia_h
            // 
            lblDia_h.AutoSize = true;
            lblDia_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblDia_h.Location = new Point(25, 84);
            lblDia_h.Name = "lblDia_h";
            lblDia_h.Size = new Size(44, 22);
            lblDia_h.TabIndex = 2;
            lblDia_h.Text = "Dia:";
            // 
            // cmbDia_h
            // 
            cmbDia_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbDia_h.FormattingEnabled = true;
            cmbDia_h.Items.AddRange(new object[] { "Lunes", "Martes", "Miercoles", "Jueves", "Viernes", "Sabado", "Domingo" });
            cmbDia_h.Location = new Point(112, 84);
            cmbDia_h.Name = "cmbDia_h";
            cmbDia_h.Size = new Size(151, 30);
            cmbDia_h.TabIndex = 3;
            // 
            // dtpInicio
            // 
            dtpInicio.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            dtpInicio.Location = new Point(95, 136);
            dtpInicio.Name = "dtpInicio";
            dtpInicio.Size = new Size(330, 30);
            dtpInicio.TabIndex = 4;
            // 
            // lblInicio_h
            // 
            lblInicio_h.AutoSize = true;
            lblInicio_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblInicio_h.Location = new Point(25, 136);
            lblInicio_h.Name = "lblInicio_h";
            lblInicio_h.Size = new Size(63, 22);
            lblInicio_h.TabIndex = 5;
            lblInicio_h.Text = "Inicio:";
            // 
            // lblFin_h
            // 
            lblFin_h.AutoSize = true;
            lblFin_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblFin_h.Location = new Point(29, 183);
            lblFin_h.Name = "lblFin_h";
            lblFin_h.Size = new Size(39, 22);
            lblFin_h.TabIndex = 6;
            lblFin_h.Text = "Fin:";
            // 
            // dtpFin
            // 
            dtpFin.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            dtpFin.Location = new Point(95, 183);
            dtpFin.Name = "dtpFin";
            dtpFin.Size = new Size(330, 30);
            dtpFin.TabIndex = 7;
            // 
            // cmbCategoria_h
            // 
            cmbCategoria_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            cmbCategoria_h.FormattingEnabled = true;
            cmbCategoria_h.Items.AddRange(new object[] { "Infantil", "Juvenil", "Mayor" });
            cmbCategoria_h.Location = new Point(139, 238);
            cmbCategoria_h.Name = "cmbCategoria_h";
            cmbCategoria_h.Size = new Size(151, 30);
            cmbCategoria_h.TabIndex = 8;
            // 
            // lblCategoria_h
            // 
            lblCategoria_h.AutoSize = true;
            lblCategoria_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            lblCategoria_h.Location = new Point(29, 238);
            lblCategoria_h.Name = "lblCategoria_h";
            lblCategoria_h.Size = new Size(104, 22);
            lblCategoria_h.TabIndex = 9;
            lblCategoria_h.Text = "Categoria:";
            // 
            // btnGuardar_h
            // 
            btnGuardar_h.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic);
            btnGuardar_h.Location = new Point(24, 295);
            btnGuardar_h.Name = "btnGuardar_h";
            btnGuardar_h.Size = new Size(135, 29);
            btnGuardar_h.TabIndex = 10;
            btnGuardar_h.Text = "Guardar horario";
            btnGuardar_h.UseVisualStyleBackColor = true;
            btnGuardar_h.Click += btnGuardar_h_Click;
            // 
            // dgvHorarios
            // 
            dgvHorarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHorarios.Location = new Point(490, 12);
            dgvHorarios.Name = "dgvHorarios";
            dgvHorarios.RowHeadersWidth = 51;
            dgvHorarios.Size = new Size(718, 603);
            dgvHorarios.TabIndex = 11;
            // 
            // frmHorarios
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1220, 642);
            Controls.Add(dgvHorarios);
            Controls.Add(btnGuardar_h);
            Controls.Add(lblCategoria_h);
            Controls.Add(cmbCategoria_h);
            Controls.Add(dtpFin);
            Controls.Add(lblFin_h);
            Controls.Add(lblInicio_h);
            Controls.Add(dtpInicio);
            Controls.Add(cmbDia_h);
            Controls.Add(lblDia_h);
            Controls.Add(lblAlumno_h);
            Controls.Add(cmbAlumnos_h);
            Name = "frmHorarios";
            Text = "frmHorarios";
            Load += frmHorarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvHorarios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbAlumnos_h;
        private Label lblAlumno_h;
        private Label lblDia_h;
        private ComboBox cmbDia_h;
        private DateTimePicker dtpInicio;
        private Label lblInicio_h;
        private Label lblFin_h;
        private DateTimePicker dtpFin;
        private ComboBox cmbCategoria_h;
        private Label lblCategoria_h;
        private Button btnGuardar_h;
        private DataGridView dgvHorarios;
    }
}