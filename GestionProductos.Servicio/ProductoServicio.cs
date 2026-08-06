using GestionProductos.Datos.Repositorios;
using GestionProductos.Entidades;
using GestionProductos.Servicio.DTOs.Productos;
using System;
using System.Collections.Generic;

namespace GestionProductos.Servicio
{
    public class ProductoServicio
    {
        private readonly ProductoRepositorio _repositorio;

        public ProductoServicio()
        {
            _repositorio = new ProductoRepositorio();
        }

        public List<ListadoProductoDTO> ObtenerTodos()
        {
            List<Producto> listaEntidades = _repositorio.ObtenerTodos();
            List<ListadoProductoDTO> listaDtos = new List<ListadoProductoDTO>();

            foreach (Producto p in listaEntidades)
            {
                listaDtos.Add(new ListadoProductoDTO
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Precio = p.Precio,
                    Stock = p.Stock,
                    FechaRegistro = p.FechaRegistro
                });
            }

            return listaDtos;
        }

        public ListadoProductoDTO? ObtenerPorId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID debe ser mayor a cero");

            Producto? producto = _repositorio.ObtenerPorId(id);

            if (producto == null)
                return null;

            return new ListadoProductoDTO
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Precio = producto.Precio,
                Stock = producto.Stock,
                FechaRegistro = producto.FechaRegistro
            };
        }

        public void RegistrarProducto(ProductoDTO dto)
        {
            if (dto is null)
                throw new ArgumentNullException(nameof(dto), "El producto no puede ser nulo");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio");

            if (dto.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");

            if (dto.Stock < 0)
                throw new ArgumentException("El stock no puede ser menor a cero");

            List<Producto> listaActual = _repositorio.ObtenerTodos();
            foreach (Producto p in listaActual)
            {
                if (p.Nombre.Equals(dto.Nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Ya existe un producto registrado con ese nombre");
                }
            }

            Producto? entidad = new Producto
            {
                Nombre = dto.Nombre.Trim(),
                Precio = dto.Precio,
                Stock = dto.Stock,
                FechaRegistro = DateTime.Now
            };

            _repositorio.Agregar(entidad);
        }

        public void ModificarProducto(int id, ProductoDTO dto)
        {
            if (id <= 0)
                throw new ArgumentException("El ID del producto debe ser mayor a cero");

            if (dto is null)
                throw new ArgumentNullException(nameof(dto), "Los datos a modificar no pueden ser nulos");

            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException("El nombre del producto es obligatorio");

            if (dto.Precio <= 0)
                throw new ArgumentException("El precio debe ser mayor a cero");

            if (dto.Stock < 0)
                throw new ArgumentException("El stock no puede ser menor a cero");

            Producto? productoExistente = _repositorio.ObtenerPorId(id);

            if (productoExistente == null)
                throw new InvalidOperationException("El producto que intenta modificar no existe en la base de datos");

            List<Producto> listaActual = _repositorio.ObtenerTodos();
            foreach (Producto p in listaActual)
            {
                if (p.Id != id && p.Nombre.Equals(dto.Nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Ya existe otro producto registrado con ese nombre");
                }
            }

            productoExistente.Nombre = dto.Nombre.Trim();
            productoExistente.Precio = dto.Precio;
            productoExistente.Stock = dto.Stock;

            _repositorio.Actualizar(productoExistente);
        }

        public void EliminarProducto(int id)
        {
            if (id <= 0)
                throw new ArgumentException("El ID proporcionado debe ser mayor a cero");

            Producto? productoExistente = _repositorio.ObtenerPorId(id);

            if (productoExistente == null)
                throw new InvalidOperationException("El producto no existe en la base de datos");

            _repositorio.Eliminar(productoExistente);
        }
    }
}