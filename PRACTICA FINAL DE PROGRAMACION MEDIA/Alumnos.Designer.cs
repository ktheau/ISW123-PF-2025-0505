namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmAlumnos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAlumnos));
            lblNombre = new Label();
            lblApellidos = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            lblEdad = new Label();
            nudEdad = new NumericUpDown();
            lblTelefono = new Label();
            lblCategoria = new Label();
            txtTelefono = new TextBox();
            cmbCategoria = new ComboBox();
            btnGuardar = new Button();
            btnEliminar = new Button();
            chkPago = new CheckBox();
            chkPagoInscripcion = new Label();
            lblEliminar = new Label();
            txtEliminarNombre = new TextBox();
            dgvAlumnos = new DataGridView();
            lblCorreo = new Label();
            txtCorreo = new TextBox();
            pbFondo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbFondo).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.BackColor = Color.Transparent;
            lblNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(7, 20, 43);
            lblNombre.Location = new Point(39, 56);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(95, 23);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // lblApellidos
            // 
            lblApellidos.AutoSize = true;
            lblApellidos.BackColor = Color.Transparent;
            lblApellidos.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblApellidos.ForeColor = Color.FromArgb(7, 20, 43);
            lblApellidos.Location = new Point(39, 114);
            lblApellidos.Name = "lblApellidos";
            lblApellidos.Size = new Size(107, 23);
            lblApellidos.TabIndex = 1;
            lblApellidos.Text = "Apellidos:";
            // 
            // txtNombre
            // 
            txtNombre.BorderStyle = BorderStyle.None;
            txtNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtNombre.Location = new Point(146, 54);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(125, 25);
            txtNombre.TabIndex = 2;
            // 
            // txtApellido
            // 
            txtApellido.BorderStyle = BorderStyle.None;
            txtApellido.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtApellido.Location = new Point(152, 112);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(125, 25);
            txtApellido.TabIndex = 3;
            // 
            // lblEdad
            // 
            lblEdad.AutoSize = true;
            lblEdad.BackColor = Color.Transparent;
            lblEdad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEdad.ForeColor = Color.FromArgb(7, 20, 43);
            lblEdad.Location = new Point(39, 157);
            lblEdad.Name = "lblEdad";
            lblEdad.Size = new Size(65, 23);
            lblEdad.TabIndex = 4;
            lblEdad.Text = "Edad:";
            // 
            // nudEdad
            // 
            nudEdad.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            nudEdad.Location = new Point(146, 155);
            nudEdad.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            nudEdad.Name = "nudEdad";
            nudEdad.Size = new Size(150, 32);
            nudEdad.TabIndex = 5;
            nudEdad.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.BackColor = Color.Transparent;
            lblTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblTelefono.ForeColor = Color.FromArgb(7, 20, 43);
            lblTelefono.Location = new Point(39, 211);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(99, 23);
            lblTelefono.TabIndex = 6;
            lblTelefono.Text = "Telefono:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.BackColor = Color.Transparent;
            lblCategoria.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCategoria.ForeColor = Color.FromArgb(7, 20, 43);
            lblCategoria.Location = new Point(39, 270);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(114, 23);
            lblCategoria.TabIndex = 7;
            lblCategoria.Text = "Categoria:";
            // 
            // txtTelefono
            // 
            txtTelefono.BorderStyle = BorderStyle.None;
            txtTelefono.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtTelefono.Location = new Point(146, 209);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(125, 25);
            txtTelefono.TabIndex = 8;
            // 
            // cmbCategoria
            // 
            cmbCategoria.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            cmbCategoria.FormattingEnabled = true;
            cmbCategoria.Items.AddRange(new object[] { "Infantil", "Juvenil", "Mayor" });
            cmbCategoria.Location = new Point(159, 267);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(151, 31);
            cmbCategoria.TabIndex = 9;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(201, 163, 94);
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.FromArgb(7, 20, 43);
            btnGuardar.Location = new Point(34, 417);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 32);
            btnGuardar.TabIndex = 10;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Maroon;
            btnEliminar.FlatAppearance.BorderSize = 0;
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            btnEliminar.ForeColor = Color.Black;
            btnEliminar.Location = new Point(34, 524);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 32);
            btnEliminar.TabIndex = 11;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // chkPago
            // 
            chkPago.AutoSize = true;
            chkPago.BackColor = Color.Transparent;
            chkPago.FlatAppearance.BorderColor = Color.Black;
            chkPago.FlatStyle = FlatStyle.Popup;
            chkPago.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            chkPago.ForeColor = Color.FromArgb(7, 20, 43);
            chkPago.Location = new Point(39, 314);
            chkPago.Name = "chkPago";
            chkPago.Size = new Size(346, 27);
            chkPago.TabIndex = 12;
            chkPago.Text = "Pago de Inscripcion Confirmado";
            chkPago.UseVisualStyleBackColor = false;
            // 
            // chkPagoInscripcion
            // 
            chkPagoInscripcion.AutoSize = true;
            chkPagoInscripcion.Location = new Point(12, 290);
            chkPagoInscripcion.Name = "chkPagoInscripcion";
            chkPagoInscripcion.Size = new Size(0, 20);
            chkPagoInscripcion.TabIndex = 13;
            // 
            // lblEliminar
            // 
            lblEliminar.AutoSize = true;
            lblEliminar.BackColor = Color.Transparent;
            lblEliminar.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblEliminar.ForeColor = Color.FromArgb(7, 20, 43);
            lblEliminar.Location = new Point(34, 478);
            lblEliminar.Name = "lblEliminar";
            lblEliminar.Size = new Size(173, 23);
            lblEliminar.TabIndex = 14;
            lblEliminar.Text = "Eliminar Alumno:";
            // 
            // txtEliminarNombre
            // 
            txtEliminarNombre.BorderStyle = BorderStyle.None;
            txtEliminarNombre.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtEliminarNombre.Location = new Point(215, 478);
            txtEliminarNombre.Name = "txtEliminarNombre";
            txtEliminarNombre.PlaceholderText = "Nombre completo a eliminar";
            txtEliminarNombre.Size = new Size(346, 25);
            txtEliminarNombre.TabIndex = 15;
            // 
            // dgvAlumnos
            // 
            dgvAlumnos.AllowUserToAddRows = false;
            dgvAlumnos.BackgroundColor = Color.White;
            dgvAlumnos.BorderStyle = BorderStyle.None;
            dgvAlumnos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvAlumnos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAlumnos.Location = new Point(768, 11);
            dgvAlumnos.Name = "dgvAlumnos";
            dgvAlumnos.ReadOnly = true;
            dgvAlumnos.RowHeadersVisible = false;
            dgvAlumnos.RowHeadersWidth = 51;
            dgvAlumnos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlumnos.Size = new Size(1039, 733);
            dgvAlumnos.TabIndex = 16;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.BackColor = Color.Transparent;
            lblCorreo.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            lblCorreo.Location = new Point(39, 361);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(83, 23);
            lblCorreo.TabIndex = 17;
            lblCorreo.Text = "Correo:";
            // 
            // txtCorreo
            // 
            txtCorreo.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            txtCorreo.Location = new Point(146, 358);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(125, 32);
            txtCorreo.TabIndex = 18;
            // 
            // pbFondo
            // 
            pbFondo.BackColor = Color.DimGray;
            pbFondo.Dock = DockStyle.Fill;
            pbFondo.Image = (Image)resources.GetObject("pbFondo.Image");
            pbFondo.Location = new Point(0, 0);
            pbFondo.Name = "pbFondo";
            pbFondo.Size = new Size(1834, 799);
            pbFondo.SizeMode = PictureBoxSizeMode.StretchImage;
            pbFondo.TabIndex = 19;
            pbFondo.TabStop = false;
            // 
            // frmAlumnos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1834, 799);
            Controls.Add(txtCorreo);
            Controls.Add(lblCorreo);
            Controls.Add(dgvAlumnos);
            Controls.Add(txtEliminarNombre);
            Controls.Add(lblEliminar);
            Controls.Add(chkPagoInscripcion);
            Controls.Add(chkPago);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbCategoria);
            Controls.Add(txtTelefono);
            Controls.Add(lblCategoria);
            Controls.Add(lblTelefono);
            Controls.Add(nudEdad);
            Controls.Add(lblEdad);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(lblApellidos);
            Controls.Add(lblNombre);
            Controls.Add(pbFondo);
            Name = "frmAlumnos";
            Text = "frmAlumnos";
            Load += frmAlumnos_Load;
            Paint += frmAlumnos_Paint;
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAlumnos).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbFondo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private Label lblApellidos;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private Label lblEdad;
        private NumericUpDown nudEdad;
        private Label lblTelefono;
        private Label lblCategoria;
        private TextBox txtTelefono;
        private ComboBox cmbCategoria;
        private Button btnGuardar;
        private Button btnEliminar;
        private CheckBox chkPago;
        private Label chkPagoInscripcion;
        private Label lblEliminar;
        private TextBox txtEliminarNombre;
        private DataGridView dgvAlumnos;
        private Label lblCorreo;
        private TextBox txtCorreo;
        private PictureBox pbFondo;
    }
}