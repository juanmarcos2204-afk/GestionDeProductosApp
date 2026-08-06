using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Servicio.DTOs.Productos
{
    public class ListadoProductoDTO
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = null!;
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
