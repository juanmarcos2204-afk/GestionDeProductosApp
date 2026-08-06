using Microsoft.Extensions.DependencyInjection;
using GestionProductos.Datos;
using GestionProductos.Datos.Interfaces;
using GestionProductos.Datos.Repositorios;
using GestionProductos.Servicio;
using GestionProductos.Servicio.Interfaces;

namespace GestionProducto.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 1. Crear el contenedor de servicios
            var services = new ServiceCollection();

            // 2. Registrar la base de datos y repositorios (Capa de Datos)
            services.AddDbContext<AppDbContext>();
            services.AddTransient<IUsuarioRepositorio, UsuarioRepositorio>();

            // 3. Registrar los servicios de negocio (Capa de Servicio)
            services.AddTransient<IUsuarioServicio, UsuarioServicio>();

            // 4. Registrar los formularios de la interfaz
            services.AddTransient<frmLogin>();
            services.AddTransient<frmPrincipal>();

            // 5. Construir el proveedor
            var serviceProvider = services.BuildServiceProvider();

            // 6. Solicitar el formulario de inicio de sesión e iniciar la app
            var formLogin = serviceProvider.GetRequiredService<frmLogin>();
            Application.Run(formLogin);
        }
    }
}