using GestionProductos.Servicio.DTOs.Usuarios;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.Interfaces
{
    public interface IUsuarioServicio
    {
        UsuarioSesionDTO? IniciarSesion(LoginUsuarioDTO datosLogin);
        UsuarioSesionDTO RegistrarUsuario(RegistrarUsuarioDTO datosRegistro);
    }
}
