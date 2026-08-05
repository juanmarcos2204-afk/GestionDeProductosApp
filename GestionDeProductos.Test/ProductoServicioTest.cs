using Microsoft.VisualStudio.TestTools.UnitTesting;
using GestionProductos.Entidades;
using GestionProductos.Servicio;
using GestionProductos.Servicio.DTOs;

namespace GestionDeProductos.Test
{
    [TestClass]
    public sealed class ProductoServicioTest
    {
        [TestMethod]
        public void ObtenerTodos_DeberiaDevolverListaNoNula()
        {
            //Arrange
            var servicio = new ProductoServicio();

            //Act 
            var listaProductos = servicio.ObtenerTodos();

            //Assert 
            Assert.IsNotNull(listaProductos);
        }

        [TestMethod]
        public void ObtenerPorId_IdExistente_DeberiaDevolverProducto()
        {
            var servicio = new ProductoServicio();
            int idBuscado = 1;

            var producto = servicio.ObtenerPorId(idBuscado);

            Assert.IsNotNull(producto);
            Assert.AreEqual(idBuscado, producto.Id);
        }

        [TestMethod]
        public void ObtenerPorId_IdExistente_DeberiaDevolverNull()
        {
            var servicio= new ProductoServicio();
            int idInexistente = 9999;

            var producto = servicio.ObtenerPorId(idInexistente);

            Assert.IsNull(producto);
        }
    }
}
