using GestionProductos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Datos.Interfaces
{
    public interface IUsuarioRepositorio
    {
        List<Usuario> ObtenerTodos();
        Usuario? ObtenerPorNombreUsuario(string usuario);
        Usuario? ObtenerPorId(int id);
        void Agregar(Usuario usuario);  
        void Actualizar(Usuario usuario);
        void Eliminar(Usuario usuario);
    }
}
