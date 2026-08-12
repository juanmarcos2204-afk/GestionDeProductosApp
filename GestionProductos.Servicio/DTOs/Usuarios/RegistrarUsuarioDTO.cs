using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.DTOs.Usuarios
{
    public class RegistrarUsuarioDTO
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty; 
        public string Clave { get; set; } = string.Empty;
        public string Rol { get; set; } = string.Empty;
        public bool Estado { get; set; }
    }
}
