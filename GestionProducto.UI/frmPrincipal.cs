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
    }
}
