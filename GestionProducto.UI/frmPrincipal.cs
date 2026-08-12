using GestionProductos.Servicio.DTOs.Usuarios;
using GestionProductos.Servicio.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GestionProducto.UI
{
    public partial class frmPrincipal : Form
    {
        private readonly UsuarioSesionDTO _usuarioSesion;
        public frmPrincipal(UsuarioSesionDTO datosUsuario)
        {
            InitializeComponent();
            _usuarioSesion = datosUsuario;

        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void cerrarSesiónToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CargarVista(UserControl vista)
        {
            panelContenedor.Controls.Clear();

            vista.Dock = DockStyle.Fill;

            panelContenedor.Controls.Add(vista);

        }

        private void nuevoProductoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ucProductos vistaProductos = new ucProductos();
            CargarVista(vistaProductos);
        }
    }
}
