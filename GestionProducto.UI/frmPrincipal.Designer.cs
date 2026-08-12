namespace GestionProducto.UI
{
    partial class frmPrincipal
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
            menuStrip1 = new MenuStrip();
            cAJAToolStripMenuItem = new ToolStripMenuItem();
            nuevaVentaToolStripMenuItem = new ToolStripMenuItem();
            historialDeVentasToolStripMenuItem = new ToolStripMenuItem();
            rToolStripMenuItem = new ToolStripMenuItem();
            cLIENTESToolStripMenuItem = new ToolStripMenuItem();
            nuevoClienteToolStripMenuItem = new ToolStripMenuItem();
            gestiToolStripMenuItem = new ToolStripMenuItem();
            pROVEEDORESToolStripMenuItem = new ToolStripMenuItem();
            nuevoProveedorToolStripMenuItem = new ToolStripMenuItem();
            listaDeProveedoresToolStripMenuItem = new ToolStripMenuItem();
            pRODUCTOSToolStripMenuItem = new ToolStripMenuItem();
            nuevoProductoToolStripMenuItem = new ToolStripMenuItem();
            stockToolStripMenuItem = new ToolStripMenuItem();
            categoriasToolStripMenuItem = new ToolStripMenuItem();
            sISTEMAToolStripMenuItem = new ToolStripMenuItem();
            cerrarSesiónToolStripMenuItem = new ToolStripMenuItem();
            panelContenedor = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label3 = new Label();
            label2 = new Label();
            lblNombreUsuario = new Label();
            menuStrip1.SuspendLayout();
            panelContenedor.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ActiveCaption;
            menuStrip1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuStrip1.GripStyle = ToolStripGripStyle.Visible;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { cAJAToolStripMenuItem, cLIENTESToolStripMenuItem, pROVEEDORESToolStripMenuItem, pRODUCTOSToolStripMenuItem, sISTEMAToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // cAJAToolStripMenuItem
            // 
            cAJAToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevaVentaToolStripMenuItem, historialDeVentasToolStripMenuItem, rToolStripMenuItem });
            cAJAToolStripMenuItem.Name = "cAJAToolStripMenuItem";
            cAJAToolStripMenuItem.Size = new Size(98, 32);
            cAJAToolStripMenuItem.Text = "VENTAS";
            // 
            // nuevaVentaToolStripMenuItem
            // 
            nuevaVentaToolStripMenuItem.Name = "nuevaVentaToolStripMenuItem";
            nuevaVentaToolStripMenuItem.Size = new Size(269, 32);
            nuevaVentaToolStripMenuItem.Text = "Nueva Venta";
            // 
            // historialDeVentasToolStripMenuItem
            // 
            historialDeVentasToolStripMenuItem.Name = "historialDeVentasToolStripMenuItem";
            historialDeVentasToolStripMenuItem.Size = new Size(269, 32);
            historialDeVentasToolStripMenuItem.Text = "Historial de Ventas";
            // 
            // rToolStripMenuItem
            // 
            rToolStripMenuItem.Name = "rToolStripMenuItem";
            rToolStripMenuItem.Size = new Size(269, 32);
            rToolStripMenuItem.Text = "Reportes";
            // 
            // cLIENTESToolStripMenuItem
            // 
            cLIENTESToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoClienteToolStripMenuItem, gestiToolStripMenuItem });
            cLIENTESToolStripMenuItem.Name = "cLIENTESToolStripMenuItem";
            cLIENTESToolStripMenuItem.Size = new Size(111, 32);
            cLIENTESToolStripMenuItem.Text = "CLIENTES";
            // 
            // nuevoClienteToolStripMenuItem
            // 
            nuevoClienteToolStripMenuItem.Name = "nuevoClienteToolStripMenuItem";
            nuevoClienteToolStripMenuItem.Size = new Size(275, 32);
            nuevoClienteToolStripMenuItem.Text = "Nuevo Cliente";
            // 
            // gestiToolStripMenuItem
            // 
            gestiToolStripMenuItem.Name = "gestiToolStripMenuItem";
            gestiToolStripMenuItem.Size = new Size(275, 32);
            gestiToolStripMenuItem.Text = "Gestión de Clientes";
            // 
            // pROVEEDORESToolStripMenuItem
            // 
            pROVEEDORESToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoProveedorToolStripMenuItem, listaDeProveedoresToolStripMenuItem });
            pROVEEDORESToolStripMenuItem.Name = "pROVEEDORESToolStripMenuItem";
            pROVEEDORESToolStripMenuItem.Size = new Size(160, 32);
            pROVEEDORESToolStripMenuItem.Text = "PROVEEDORES";
            // 
            // nuevoProveedorToolStripMenuItem
            // 
            nuevoProveedorToolStripMenuItem.Name = "nuevoProveedorToolStripMenuItem";
            nuevoProveedorToolStripMenuItem.Size = new Size(312, 32);
            nuevoProveedorToolStripMenuItem.Text = "Nuevo Proveedor";
            // 
            // listaDeProveedoresToolStripMenuItem
            // 
            listaDeProveedoresToolStripMenuItem.Name = "listaDeProveedoresToolStripMenuItem";
            listaDeProveedoresToolStripMenuItem.Size = new Size(312, 32);
            listaDeProveedoresToolStripMenuItem.Text = "Listado de Proveedores";
            // 
            // pRODUCTOSToolStripMenuItem
            // 
            pRODUCTOSToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuevoProductoToolStripMenuItem, stockToolStripMenuItem, categoriasToolStripMenuItem });
            pRODUCTOSToolStripMenuItem.Name = "pRODUCTOSToolStripMenuItem";
            pRODUCTOSToolStripMenuItem.Size = new Size(141, 32);
            pRODUCTOSToolStripMenuItem.Text = "PRODUCTOS";
            // 
            // nuevoProductoToolStripMenuItem
            // 
            nuevoProductoToolStripMenuItem.Name = "nuevoProductoToolStripMenuItem";
            nuevoProductoToolStripMenuItem.Size = new Size(247, 32);
            nuevoProductoToolStripMenuItem.Text = "Nuevo Producto";
            nuevoProductoToolStripMenuItem.Click += nuevoProductoToolStripMenuItem_Click;
            // 
            // stockToolStripMenuItem
            // 
            stockToolStripMenuItem.Name = "stockToolStripMenuItem";
            stockToolStripMenuItem.Size = new Size(247, 32);
            stockToolStripMenuItem.Text = "Stock";
            // 
            // categoriasToolStripMenuItem
            // 
            categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            categoriasToolStripMenuItem.Size = new Size(247, 32);
            categoriasToolStripMenuItem.Text = "Categorias";
            // 
            // sISTEMAToolStripMenuItem
            // 
            sISTEMAToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cerrarSesiónToolStripMenuItem });
            sISTEMAToolStripMenuItem.Name = "sISTEMAToolStripMenuItem";
            sISTEMAToolStripMenuItem.Size = new Size(106, 32);
            sISTEMAToolStripMenuItem.Text = "SISTEMA";
            // 
            // cerrarSesiónToolStripMenuItem
            // 
            cerrarSesiónToolStripMenuItem.Name = "cerrarSesiónToolStripMenuItem";
            cerrarSesiónToolStripMenuItem.Size = new Size(218, 32);
            cerrarSesiónToolStripMenuItem.Text = "Cerrar Sesión";
            cerrarSesiónToolStripMenuItem.Click += cerrarSesiónToolStripMenuItem_Click;
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = SystemColors.ControlLight;
            panelContenedor.BorderStyle = BorderStyle.Fixed3D;
            panelContenedor.Controls.Add(label1);
            panelContenedor.Controls.Add(panel2);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Location = new Point(0, 36);
            panelContenedor.Name = "panelContenedor";
            panelContenedor.Size = new Size(800, 414);
            panelContenedor.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Showcard Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(103, 151);
            label1.Name = "label1";
            label1.Size = new Size(566, 31);
            label1.TabIndex = 3;
            label1.Text = "BIENVENIDO A EL MEJOR SISTEMA DE TODOS";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(lblNombreUsuario);
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 365);
            panel2.Name = "panel2";
            panel2.Size = new Size(796, 45);
            panel2.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(734, 16);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 5;
            label3.Text = "label3";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(371, 16);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 4;
            label2.Text = "label2";
            // 
            // lblNombreUsuario
            // 
            lblNombreUsuario.AutoSize = true;
            lblNombreUsuario.Location = new Point(8, 16);
            lblNombreUsuario.Name = "lblNombreUsuario";
            lblNombreUsuario.Size = new Size(131, 20);
            lblNombreUsuario.TabIndex = 3;
            lblNombreUsuario.Text = "txtNombreUsuario";
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panelContenedor);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "frmPrincipal";
            Text = "frmPrincipal";
            Load += frmPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelContenedor.ResumeLayout(false);
            panelContenedor.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem cAJAToolStripMenuItem;
        private ToolStripMenuItem cLIENTESToolStripMenuItem;
        private ToolStripMenuItem pROVEEDORESToolStripMenuItem;
        private ToolStripMenuItem pRODUCTOSToolStripMenuItem;
        private Panel panelContenedor;
        private Panel panel2;
        private Label label3;
        private Label label2;
        private Label lblNombreUsuario;
        private ToolStripMenuItem nuevaVentaToolStripMenuItem;
        private ToolStripMenuItem historialDeVentasToolStripMenuItem;
        private ToolStripMenuItem rToolStripMenuItem;
        private ToolStripMenuItem nuevoClienteToolStripMenuItem;
        private ToolStripMenuItem gestiToolStripMenuItem;
        private ToolStripMenuItem nuevoProveedorToolStripMenuItem;
        private ToolStripMenuItem listaDeProveedoresToolStripMenuItem;
        private ToolStripMenuItem nuevoProductoToolStripMenuItem;
        private ToolStripMenuItem stockToolStripMenuItem;
        private ToolStripMenuItem categoriasToolStripMenuItem;
        private ToolStripMenuItem sISTEMAToolStripMenuItem;
        private ToolStripMenuItem cerrarSesiónToolStripMenuItem;
        private Label label1;
    }
}