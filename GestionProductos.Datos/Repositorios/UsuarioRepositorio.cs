using GestionProductos.Datos.Interfaces;
using GestionProductos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Datos.Repositorios
{
    public class UsuarioRepositorio:IUsuarioRepositorio
    {
        public List<Usuario> ObtenerTodos()
        {
            using (var context = new AppDbContext())
            {
                return context.Usuarios.ToList();
            }
        }

        public Usuario? ObtenerPorNombreUsuario(string usuario)
        {
            using (var context = new AppDbContext())
            {
                return context.Usuarios.FirstOrDefault(u => u.NombreUsuario == usuario);
            }
        }

        public Usuario? ObtenerPorId(int id)
        {
            using ( var context = new AppDbContext())
            {
                return context.Usuarios.Find(id);
            }
        }

        public void Agregar(Usuario usuario)
        {
            using (var context = new AppDbContext())
            {
                context.Usuarios.Add(usuario);
                context.SaveChanges();
            }
        }
        
        public void Actualizar(Usuario usuario)
        {
            using(var context = new AppDbContext())
            {
                context.Usuarios.Update(usuario);
                context.SaveChanges();
            }
        }

        public void Eliminar(Usuario usuario)
        {
            using( var context = new AppDbContext())
            {
                context.Usuarios.Remove(usuario);
                context.SaveChanges();
            }
        }
    }
}
