using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.DTOs.Usuarios
{
    public class LoginUsuarioDTO
    {
        public string NombreUsuario { get; set; } = string.Empty;
        public string Clave { get; set; } = string.Empty;
    }
}
