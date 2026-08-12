using System;
using System.Collections.Generic;
using System.Text;
using GestionProductos.Servicio.Interfaces;
using GestionProductos.Datos.Interfaces;
using GestionProductos.Entidades;
using GestionProductos.Servicio.DTOs.Usuarios;

namespace GestionProductos.Servicio
{
    public class UsuarioServicio:IUsuarioServicio
    {
        private readonly IUsuarioRepositorio _usuarioRepositorio;

        public UsuarioServicio(IUsuarioRepositorio repositorio)
        {
            _usuarioRepositorio = repositorio;
        }

        public UsuarioSesionDTO? IniciarSesion(LoginUsuarioDTO datosLogin)
        {
            var usuarioEncontrado = _usuarioRepositorio.ObtenerPorNombreUsuario(datosLogin.NombreUsuario);

            if (usuarioEncontrado is null) throw new ArgumentException("Usuario o contraseña incorrectos");
            if (usuarioEncontrado.Clave != datosLogin.Clave) throw new ArgumentException("Usuario o contraseña incorrectos");

            return new UsuarioSesionDTO
            {
                Id = usuarioEncontrado.Id,
                NombreUsuario = usuarioEncontrado.NombreUsuario,
                Rol = usuarioEncontrado.Rol,
            };
        }

        public UsuarioSesionDTO RegistrarUsuario(RegistrarUsuarioDTO datosRegistro)
        {
            var usuarioExistente = _usuarioRepositorio.ObtenerPorNombreUsuario(datosRegistro.NombreUsuario);

            if (usuarioExistente is not null) throw new ArgumentException("Elija otro nombre de usuario");

            var nuevoUsuario = new Usuario
            {
                NombreUsuario = datosRegistro.NombreUsuario,
                NombreCompleto = datosRegistro.NombreCompleto,
                Clave = datosRegistro.Clave,
                Rol = datosRegistro.Rol,
                Estado = true,
            };


            _usuarioRepositorio.Agregar(nuevoUsuario);

            return new UsuarioSesionDTO
            {
                NombreUsuario = nuevoUsuario.NombreUsuario,
                Rol = nuevoUsuario.Rol,
            };

        }
    }
}
