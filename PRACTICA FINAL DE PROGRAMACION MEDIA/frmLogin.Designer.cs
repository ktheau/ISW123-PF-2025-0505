namespace PRACTICA_FINAL_DE_PROGRAMACION_MEDIA
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lblAcceso = new Label();
            panel1 = new Panel();
            btnAcceder = new Button();
            lblContrasena = new Label();
            lblUsuario = new Label();
            txtContrasena = new TextBox();
            txtUsuario = new TextBox();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblAcceso
            // 
            lblAcceso.AutoSize = true;
            lblAcceso.Font = new Font("Century Gothic", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAcceso.ForeColor = Color.FromArgb(201, 163, 94);
            lblAcceso.Location = new Point(31, 21);
            lblAcceso.Name = "lblAcceso";
            lblAcceso.Size = new Size(401, 27);
            lblAcceso.TabIndex = 0;
            lblAcceso.Text = "Acceso - Aurora Club de Natacion";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(15, 37, 66);
            panel1.Controls.Add(btnAcceder);
            panel1.Controls.Add(lblContrasena);
            panel1.Controls.Add(lblUsuario);
            panel1.Controls.Add(txtContrasena);
            panel1.Controls.Add(txtUsuario);
            panel1.Controls.Add(lblAcceso);
            panel1.Location = new Point(503, 27);
            panel1.Name = "panel1";
            panel1.Size = new Size(458, 352);
            panel1.TabIndex = 1;
            // 
            // btnAcceder
            // 
            btnAcceder.BackColor = Color.FromArgb(201, 163, 94);
            btnAcceder.FlatStyle = FlatStyle.Flat;
            btnAcceder.Font = new Font("Century Gothic", 12F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAcceder.ForeColor = Color.FromArgb(7, 20, 43);
            btnAcceder.Location = new Point(99, 269);
            btnAcceder.Name = "btnAcceder";
            btnAcceder.Size = new Size(250, 40);
            btnAcceder.TabIndex = 5;
            btnAcceder.Text = "Acceder";
            btnAcceder.UseVisualStyleBackColor = false;
            btnAcceder.Click += btnAcceder_Click;
            // 
            // lblContrasena
            // 
            lblContrasena.AutoSize = true;
            lblContrasena.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContrasena.ForeColor = Color.FromArgb(201, 163, 94);
            lblContrasena.Location = new Point(31, 143);
            lblContrasena.Name = "lblContrasena";
            lblContrasena.Size = new Size(48, 23);
            lblContrasena.TabIndex = 4;
            lblContrasena.Text = "PIN:";
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.ForeColor = Color.FromArgb(201, 163, 94);
            lblUsuario.Location = new Point(31, 84);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(87, 23);
            lblUsuario.TabIndex = 3;
            lblUsuario.Text = "Usuario:";
            // 
            // txtContrasena
            // 
            txtContrasena.BackColor = Color.FromArgb(26, 54, 93);
            txtContrasena.BorderStyle = BorderStyle.None;
            txtContrasena.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtContrasena.ForeColor = Color.White;
            txtContrasena.Location = new Point(125, 144);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.PasswordChar = '●';
            txtContrasena.Size = new Size(183, 23);
            txtContrasena.TabIndex = 2;
            // 
            // txtUsuario
            // 
            txtUsuario.BackColor = Color.FromArgb(26, 54, 93);
            txtUsuario.BorderStyle = BorderStyle.None;
            txtUsuario.Font = new Font("Century Gothic", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.Location = new Point(125, 84);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(183, 23);
            txtUsuario.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(98, 45);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(302, 372);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.None;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(panel1);
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(111, 103);
            panel2.Name = "panel2";
            panel2.Size = new Size(1000, 513);
            panel2.TabIndex = 3;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(7, 20, 43);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1220, 701);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "frmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmLogin";
            Load += frmLogin_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label lblAcceso;
        private Panel panel1;
        private TextBox txtContrasena;
        private TextBox txtUsuario;
        private Label lblContrasena;
        private Label lblUsuario;
        private Button btnAcceder;
        private PictureBox pictureBox1;
        private Panel panel2;
    }
}