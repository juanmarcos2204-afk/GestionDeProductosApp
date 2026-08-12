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
    public partial class frmUsuarioRegistro : Form
    {
        private readonly IUsuarioServicio _usuarioServicio;
        public frmUsuarioRegistro(IUsuarioServicio usuarioServicio)
        {
            InitializeComponent();
            _usuarioServicio = usuarioServicio;

        }
        private void frmUsuarioRegistro_Load(object sender, EventArgs e)
        {
            txtNombreCompleto.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var datosUsuario = new RegistrarUsuarioDTO()
                {
                    NombreUsuario = txtNombreUsuario.Text,
                    NombreCompleto = txtNombreCompleto.Text,
                    Clave = txtClave.Text,
                    Rol = txtRol.Text,
                };

                UsuarioSesionDTO usuarioSesion = _usuarioServicio.RegistrarUsuario(datosUsuario);
                MessageBox.Show("¡Usuario Creado con éxito!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
