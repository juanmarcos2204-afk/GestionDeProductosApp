using System;
using System.Collections.Generic;
using System.Text;

namespace GestionProductos.Entidades
{
    public class Usuario
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _nombreUsuario = null!;

        public string NombreUsuario
        {
            get { return _nombreUsuario; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombreUsuario = value;
                }
                else
                {
                    throw new ArgumentException("El nombre de usuario no puede ser nulo" +
                        " ni contener espacios en blanco");
                }
            }
        }

        private string _nombreCompleto = null!;

        public string NombreCompleto
        {
            get { return _nombreCompleto; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombreCompleto = value;
                }
                else
                {
                    throw new ArgumentException("El nombre completo no puede ser nulo" +
                        " ni tener espacios en blancos");
                }
            }
        }


        private string _clave = null!;

        public string Clave
        {
            get { return _clave; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _clave = value;
                }
                else
                {
                    throw new ArgumentException("La contraseña no puede ser nula" +
                        " ni tener espacios en blanco");
                }
            }
        }

        private string _rol = null!;

        public string Rol
        {
            get { return _rol; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _rol = value;
                }
                else
                {
                    throw new ArgumentException("El rol no puede ser nulo" +
                        " ni tener espacios en blanco");
                }

            }
        }

        private bool _estado;

        public bool Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }


    }
}
