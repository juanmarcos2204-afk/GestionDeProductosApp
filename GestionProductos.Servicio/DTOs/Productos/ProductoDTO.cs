using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.DTOs.Productos
{
    public class ProductoDTO
    {
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}
