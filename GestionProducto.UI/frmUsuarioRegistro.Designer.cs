namespace GestionProducto.UI
{
    partial class frmUsuarioRegistro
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
            lblTitulo = new Label();
            txtNombreUsuario = new TextBox();
            txtClave = new TextBox();
            txtRol = new TextBox();
            lblNombreUsuario = new Label();
            lblClave = new Label();
            lblRol = new Label();
            grpDatos = new GroupBox();
            lblNombreCompleto = new Label();
            txtNombreCompleto = new TextBox();
            btnVolver = new Button();
            btnGuardar = new Button();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(282, 35);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(207, 38);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Crea tu cuenta";
            // 
            // txtNombreUsuario
            // 
            txtNombreUsuario.Location = new Point(301, 104);
            txtNombreUsuario.Name = "txtNombreUsuario";
            txtNombreUsuario.Size = new Size(268, 31);
            txtNombreUsuario.TabIndex = 1;
            // 
            // txtClave
            // 
            txtClave.Location = new Point(301, 158);
            txtClave.Name = "txtClave";
            txtClave.Size = new Size(268, 31);
            txtClave.TabIndex = 2;
            // 
            // txtRol
            // 
            txtRol.Location = new Point(301, 205);
            txtRol.Name = "txtRol";
            txtRol.Size = new Size(268, 31);
            txtRol.TabIndex = 3;
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(29, 107);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(266, 25);
            lblNombreUsuario.TabIndex = 4;
            lblNombreUsuario.Text = "Ingrese su nombre de usuario:";
            // 
            // lblClave
            // 
            lblClave.AutoSize = true;
            lblClave.Location = new Point(85, 164);
            lblClave.Name = "lblClave";
            lblClave.Size = new Size(210, 25);
            lblClave.TabIndex = 5;
            lblClave.Text = "Ingrese una contraseña:";
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Location = new Point(44, 208);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(251, 25);
            lblRol.TabIndex = 6;
            lblRol.Text = "Ingrese el rol que va a tener:";
            // 
            // grpDatos
            // 
            grpDatos.BackColor = Color.WhiteSmoke;
            grpDatos.Controls.Add(lblNombreCompleto);
            grpDatos.Controls.Add(txtNombreCompleto);
            grpDatos.Controls.Add(btnVolver);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(txtRol);
            grpDatos.Controls.Add(lblRol);
            grpDatos.Controls.Add(txtClave);
            grpDatos.Controls.Add(lblClave);
            grpDatos.Controls.Add(txtNombreUsuario);
            grpDatos.Controls.Add(lblNombreUsuario);
            grpDatos.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDatos.Location = new Point(55, 85);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(687, 364);
            grpDatos.TabIndex = 7;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del nuevo usuario a crear";
            // 
            // lblNombreCompleto
            // 
            lblNombreCompleto.AutoSize = true;
            lblNombreCompleto.Location = new Point(38, 66);
            lblNombreCompleto.Name = "lblNombreCompleto";
            lblNombreCompleto.Size = new Size(257, 25);
            lblNombreCompleto.TabIndex = 11;
            lblNombreCompleto.Text = "Ingrese su nombre completo:";
            // 
            // txtNombreCompleto
            // 
            txtNombreCompleto.Location = new Point(301, 60);
            txtNombreCompleto.Name = "txtNombreCompleto";
            txtNombreCompleto.Size = new Size(268, 31);
            txtNombreCompleto.TabIndex = 10;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(363, 281);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(118, 77);
            btnVolver.TabIndex = 9;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(177, 281);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(118, 77);
            btnGuardar.TabIndex = 8;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // frmUsuarioRegistro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gainsboro;
            ClientSize = new Size(800, 486);
            Controls.Add(grpDatos);
            Controls.Add(lblTitulo);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            Name = "frmUsuarioRegistro";
            Text = "frmUsuarioRegistro";
            Load += frmUsuarioRegistro_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private TextBox txtNombreUsuario;
        private TextBox txtClave;
        private TextBox txtRol;
        private Label lblNombreUsuario;
        private Label lblClave;
        private Label lblRol;
        private GroupBox grpDatos;
        private Button btnGuardar;
        private Button btnVolver;
        private TextBox txtNombreCompleto;
        private Label lblNombreCompleto;
    }
}