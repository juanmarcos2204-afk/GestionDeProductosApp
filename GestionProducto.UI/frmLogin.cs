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
    public partial class frmLogin : Form
    {
        private readonly IUsuarioServicio _usuarioServicio;
        public frmLogin(IUsuarioServicio usuarioServicio)
        {
            InitializeComponent();
            _usuarioServicio = usuarioServicio;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            try
            {
                var datosUsuario = new LoginUsuarioDTO()
                {
                    NombreUsuario = txtNombreUsuario.Text,
                    Clave = txtClaveUsuario.Text,
                };

                UsuarioSesionDTO? usuarioSesion = _usuarioServicio.IniciarSesion(datosUsuario);

                frmPrincipal frmPrincipal = new frmPrincipal(usuarioSesion);
                frmPrincipal.Show();
                this.Hide();

            }
            catch (FormatException)
            {
                MessageBox.Show("Los datos ingresados no son validos", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            
            frmUsuarioRegistro frmRegistro = new frmUsuarioRegistro(_usuarioServicio);
            frmRegistro.Show();
        }
    }
}