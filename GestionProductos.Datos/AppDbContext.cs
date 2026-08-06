using GestionProductos.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GestionProductos.Datos
{
    public class AppDbContext : DbContext
    {
        public DbSet<Producto> Producto { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Cambia '.\SQLEXPRESS' por el nombre de tu servidor local si es distinto (ej. '.' o '(localdb)\MSSQLLocalDB')
                optionsBuilder.UseSqlServer("Server=DESKTOP-T0RD0J0\\SQLEXPRESS;Database=GestionDeProductosApp;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }
    }
}
