namespace GestionProducto.UI
{
    partial class frmGestionDeProductos
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvProductos = new DataGridView();
            grpDatos = new GroupBox();
            lblStock = new Label();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            txtNombre = new TextBox();
            txtId = new TextBox();
            lblPrecio = new Label();
            lblNombre = new Label();
            lblId = new Label();
            btnAgregar = new Button();
            btnLimpiar = new Button();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            grpDatos.SuspendLayout();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(12, 319);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(1124, 253);
            dgvProductos.TabIndex = 0;
            dgvProductos.CellClick += dgvProductos_CellClick;
            // 
            // grpDatos
            // 
            grpDatos.Controls.Add(lblStock);
            grpDatos.Controls.Add(txtPrecio);
            grpDatos.Controls.Add(txtStock);
            grpDatos.Controls.Add(txtNombre);
            grpDatos.Controls.Add(txtId);
            grpDatos.Controls.Add(lblPrecio);
            grpDatos.Controls.Add(lblNombre);
            grpDatos.Controls.Add(lblId);
            grpDatos.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            grpDatos.Location = new Point(12, 22);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(583, 197);
            grpDatos.TabIndex = 1;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del Producto";
            // 
            // lblStock
            // 
            lblStock.AutoSize = true;
            lblStock.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStock.Location = new Point(40, 116);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(51, 20);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(103, 146);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(177, 31);
            txtPrecio.TabIndex = 7;
            // 
            // txtStock
            // 
            txtStock.Location = new Point(103, 105);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(123, 31);
            txtStock.TabIndex = 6;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(103, 68);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(369, 31);
            txtNombre.TabIndex = 5;
            // 
            // txtId
            // 
            txtId.Location = new Point(103, 29);
            txtId.Name = "txtId";
            txtId.Size = new Size(92, 31);
            txtId.TabIndex = 4;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrecio.Location = new Point(35, 157);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(56, 20);
            lblPrecio.TabIndex = 3;
            lblPrecio.Text = "Precio:";
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNombre.Location = new Point(21, 75);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(70, 20);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblId.Location = new Point(65, 36);
            lblId.Name = "lblId";
            lblId.Size = new Size(26, 20);
            lblId.TabIndex = 1;
            lblId.Text = "Id:";
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(12, 235);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(110, 67);
            btnAgregar.TabIndex = 2;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(485, 235);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 67);
            btnLimpiar.TabIndex = 5;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(328, 235);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 67);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            btnEditar.Location = new Point(167, 235);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(110, 67);
            btnEditar.TabIndex = 7;
            btnEditar.Text = "Editar";
            btnEditar.UseVisualStyleBackColor = true;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnSalir
            // 
            btnSalir.Location = new Point(1018, 22);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(118, 39);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Volver";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // frmGestionDeProductos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1148, 584);
            Controls.Add(btnSalir);
            Controls.Add(btnEditar);
            Controls.Add(btnEliminar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnAgregar);
            Controls.Add(grpDatos);
            Controls.Add(dgvProductos);
            Name = "frmGestionDeProductos";
            Text = "Gestión De Productos";
            Load += frmGestionDeProductos_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvProductos;
        private GroupBox grpDatos;
        private Label lblPrecio;
        private Label lblNombre;
        private Label lblId;
        private Button btnAgregar;
        private Button btnLimpiar;
        private Button btnEliminar;
        private Button btnEditar;
        private Button btnSalir;
        private Label lblStock;
        private TextBox txtPrecio;
        private TextBox txtStock;
        private TextBox txtNombre;
        private TextBox txtId;
    }
}
