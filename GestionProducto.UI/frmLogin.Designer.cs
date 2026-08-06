namespace GestionProducto.UI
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
            Logo = new Panel();
            Login = new Panel();
            lblContraseña = new Label();
            lblNombre = new Label();
            lblIniciarSesion = new Label();
            txtNombreUsuario = new TextBox();
            btnRegistrar = new Button();
            btnIniciarSesion = new Button();
            txtClaveUsuario = new TextBox();
            Login.SuspendLayout();
            SuspendLayout();
            // 
            // Logo
            // 
            Logo.BackColor = SystemColors.GradientActiveCaption;
            Logo.Dock = DockStyle.Left;
            Logo.Location = new Point(0, 0);
            Logo.Name = "Logo";
            Logo.Size = new Size(312, 450);
            Logo.TabIndex = 0;
            // 
            // Login
            // 
            Login.BackColor = SystemColors.GradientInactiveCaption;
            Login.Controls.Add(txtClaveUsuario);
            Login.Controls.Add(lblContraseña);
            Login.Controls.Add(lblNombre);
            Login.Controls.Add(lblIniciarSesion);
            Login.Controls.Add(txtNombreUsuario);
            Login.Controls.Add(btnRegistrar);
            Login.Controls.Add(btnIniciarSesion);
            Login.Dock = DockStyle.Fill;
            Login.Location = new Point(312, 0);
            Login.Name = "Login";
            Login.Size = new Size(433, 450);
            Login.TabIndex = 1;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(58, 191);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(114, 28);
            lblContraseña.TabIndex = 6;
            lblContraseña.Text = "Contraseña";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(58, 107);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(162, 28);
            lblNombre.TabIndex = 5;
            lblNombre.Text = "Nombre Usuario";
            // 
            // lblIniciarSesion
            // 
            lblIniciarSesion.AutoSize = true;
            lblIniciarSesion.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIniciarSesion.Location = new Point(120, 31);
            lblIniciarSesion.Name = "lblIniciarSesion";
            lblIniciarSesion.Size = new Size(191, 38);
            lblIniciarSesion.TabIndex = 4;
            lblIniciarSesion.Text = "Iniciar Sesión";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(58, 138);
            txtNombreUsuario.Multiline = true;
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(306, 48);
            txtNombreUsuario.TabIndex = 2;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(58, 369);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(306, 58);
            btnRegistrar.TabIndex = 1;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnIniciarSesion
            // 
            btnIniciarSesion.Location = new Point(58, 301);
            btnIniciarSesion.Name = "btnIniciarSesion";
            btnIniciarSesion.Size = new Size(306, 62);
            btnIniciarSesion.TabIndex = 0;
            btnIniciarSesion.Text = "Iniciar";
            btnIniciarSesion.UseVisualStyleBackColor = true;
            btnIniciarSesion.Click += btnIniciarSesion_Click;
            // 
            // txtClaveUsuario
            // 
            txtClaveUsuario.Location = new Point(58, 222);
            txtClaveUsuario.Multiline = true;
            txtClaveUsuario.Name = "txtClaveUsuario";
            txtClaveUsuario.Size = new Size(306, 48);
            txtClaveUsuario.TabIndex = 7;
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(745, 450);
            Controls.Add(Login);
            Controls.Add(Logo);
            Name = "frmLogin";
            Text = "frmLogin";
            Load += frmLogin_Load;
            Login.ResumeLayout(false);
            Login.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel Logo;
        private Panel Login;
        private Button btnRegistrar;
        private Button btnIniciarSesion;
        private Label lblNombre;
        private Label lblIniciarSesion;
        private TextBox txtNombreUsuario;
        private Label lblContraseña;
        private TextBox txtClaveUsuario;
    }
}