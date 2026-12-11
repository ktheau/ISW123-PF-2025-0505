namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            lblMain = new Label();
            pnlSidebar = new Panel();
            btnAlumnos = new Button();
            btnCompetencias = new Button();
            btnMensualidades = new Button();
            btnHorarios = new Button();
            pbLogo = new PictureBox();
            pnlArriba = new Panel();
            btnAdios = new Button();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbLogo).BeginInit();
            pnlArriba.SuspendLayout();
            SuspendLayout();
            // 
            // lblMain
            // 
            lblMain.AutoSize = true;
            lblMain.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMain.ForeColor = Color.White;
            lblMain.Location = new Point(55, 43);
            lblMain.Name = "lblMain";
            lblMain.Size = new Size(514, 31);
            lblMain.TabIndex = 1;
            lblMain.Text = "Aurora - Club de Natación. Bienvenido, admin!";
            lblMain.Click += lblMain_Click;
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 37, 66);
            pnlSidebar.Controls.Add(btnAlumnos);
            pnlSidebar.Controls.Add(btnCompetencias);
            pnlSidebar.Controls.Add(btnMensualidades);
            pnlSidebar.Controls.Add(btnHorarios);
            pnlSidebar.Controls.Add(pbLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(250, 694);
            pnlSidebar.TabIndex = 2;
            pnlSidebar.Paint += pnlSidebar_Paint;
            // 
            // btnAlumnos
            // 
            btnAlumnos.BackColor = Color.Transparent;
            btnAlumnos.FlatAppearance.BorderSize = 0;
            btnAlumnos.FlatStyle = FlatStyle.Flat;
            btnAlumnos.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAlumnos.ForeColor = Color.FromArgb(201, 163, 94);
            btnAlumnos.Location = new Point(0, 250);
            btnAlumnos.Name = "btnAlumnos";
            btnAlumnos.Padding = new Padding(20, 0, 0, 0);
            btnAlumnos.Size = new Size(250, 50);
            btnAlumnos.TabIndex = 7;
            btnAlumnos.Text = "Alumnos";
            btnAlumnos.TextAlign = ContentAlignment.MiddleLeft;
            btnAlumnos.UseVisualStyleBackColor = false;
            btnAlumnos.Click += btnAlumnos_Click;
            // 
            // btnCompetencias
            // 
            btnCompetencias.BackColor = Color.Transparent;
            btnCompetencias.FlatAppearance.BorderSize = 0;
            btnCompetencias.FlatStyle = FlatStyle.Flat;
            btnCompetencias.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCompetencias.ForeColor = Color.FromArgb(201, 163, 94);
            btnCompetencias.Location = new Point(0, 430);
            btnCompetencias.Name = "btnCompetencias";
            btnCompetencias.Padding = new Padding(20, 0, 0, 0);
            btnCompetencias.Size = new Size(250, 50);
            btnCompetencias.TabIndex = 6;
            btnCompetencias.Text = "Competencias";
            btnCompetencias.TextAlign = ContentAlignment.MiddleLeft;
            btnCompetencias.UseVisualStyleBackColor = false;
            btnCompetencias.Click += btnCompetencias_Click;
            // 
            // btnMensualidades
            // 
            btnMensualidades.BackColor = Color.Transparent;
            btnMensualidades.FlatAppearance.BorderSize = 0;
            btnMensualidades.FlatStyle = FlatStyle.Flat;
            btnMensualidades.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMensualidades.ForeColor = Color.FromArgb(201, 163, 94);
            btnMensualidades.Location = new Point(0, 370);
            btnMensualidades.Name = "btnMensualidades";
            btnMensualidades.Padding = new Padding(20, 0, 0, 0);
            btnMensualidades.Size = new Size(250, 50);
            btnMensualidades.TabIndex = 5;
            btnMensualidades.Text = "Mensualidades";
            btnMensualidades.TextAlign = ContentAlignment.MiddleLeft;
            btnMensualidades.UseVisualStyleBackColor = false;
            btnMensualidades.Click += btnMensualidades_Click;
            // 
            // btnHorarios
            // 
            btnHorarios.BackColor = Color.Transparent;
            btnHorarios.FlatAppearance.BorderSize = 0;
            btnHorarios.FlatStyle = FlatStyle.Flat;
            btnHorarios.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHorarios.ForeColor = Color.FromArgb(201, 163, 94);
            btnHorarios.Location = new Point(0, 310);
            btnHorarios.Name = "btnHorarios";
            btnHorarios.Padding = new Padding(20, 0, 0, 0);
            btnHorarios.Size = new Size(250, 50);
            btnHorarios.TabIndex = 4;
            btnHorarios.Text = "Horarios";
            btnHorarios.TextAlign = ContentAlignment.MiddleLeft;
            btnHorarios.UseVisualStyleBackColor = false;
            btnHorarios.Click += btnHorarios_Click;
            // 
            // pbLogo
            // 
            pbLogo.BackColor = Color.FromArgb(15, 37, 66);
            pbLogo.Image = (Image)resources.GetObject("pbLogo.Image");
            pbLogo.Location = new Point(22, 0);
            pbLogo.Name = "pbLogo";
            pbLogo.Size = new Size(200, 200);
            pbLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pbLogo.TabIndex = 4;
            pbLogo.TabStop = false;
            pbLogo.Click += pbLogo_Click;
            // 
            // pnlArriba
            // 
            pnlArriba.AutoScrollMargin = new Size(0, 50);
            pnlArriba.Controls.Add(btnAdios);
            pnlArriba.Controls.Add(lblMain);
            pnlArriba.Dock = DockStyle.Top;
            pnlArriba.Location = new Point(250, 0);
            pnlArriba.Name = "pnlArriba";
            pnlArriba.Size = new Size(1484, 125);
            pnlArriba.TabIndex = 4;
            // 
            // btnAdios
            // 
            btnAdios.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdios.BackColor = Color.Transparent;
            btnAdios.FlatAppearance.BorderSize = 0;
            btnAdios.FlatStyle = FlatStyle.Flat;
            btnAdios.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdios.ForeColor = Color.White;
            btnAdios.Location = new Point(1304, 12);
            btnAdios.Name = "btnAdios";
            btnAdios.Size = new Size(168, 46);
            btnAdios.TabIndex = 5;
            btnAdios.Text = "Cerrar Sesion";
            btnAdios.TextAlign = ContentAlignment.TopRight;
            btnAdios.UseVisualStyleBackColor = false;
            btnAdios.Click += btnAdios_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(7, 20, 43);
            ClientSize = new Size(1734, 694);
            Controls.Add(pnlArriba);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.None;
            IsMdiContainer = true;
            Name = "frmMain";
            Text = "frmMain";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbLogo).EndInit();
            pnlArriba.ResumeLayout(false);
            pnlArriba.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblMain;
        private Panel pnlSidebar;
        private PictureBox pbLogo;
        private Button btnHorarios;
        private Button btnAlumnos;
        private Button btnCompetencias;
        private Button btnMensualidades;
        private Panel pnlArriba;
        private Button btnAdios;
    }
}