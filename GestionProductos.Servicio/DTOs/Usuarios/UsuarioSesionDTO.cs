using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.DTOs.Usuarios
{
    public class UsuarioSesionDTO
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
    }
}
