using GestionProductos.Entidades;

namespace GestionProductos.Datos.Repositorios
{
    public class ProductoRepositorio
    {
        public List<Producto> ObtenerTodos()
        {
            using (var context = new AppDbContext())
            {
                return context.Producto.ToList();
            }
        }

        public Producto? ObtenerPorId(int id)
        {
            using (var context = new AppDbContext())
            {
                return context.Producto.Find(id);
            }
        }

        public void Agregar(Producto producto)
        {
            using (var context = new AppDbContext())
            {
                context.Producto.Add(producto);
                context.SaveChanges();
            }
        }

        public void Actualizar(Producto producto)
        {
            using (var context = new AppDbContext())
            {
                context.Producto.Update(producto);
                context.SaveChanges();
            }
        }

        public void Eliminar(Producto producto)
        {
            using (var context = new AppDbContext())
            {
                context.Producto.Remove(producto);
                context.SaveChanges();
            }
        }
    }
}
