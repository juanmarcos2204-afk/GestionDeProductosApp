namespace GestionProductos.Entidades
{
    public class Producto
    {
        private int _id;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        private string _nombre = null!;

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombre = value.Trim();
                }
                else
                {
                    throw new ArgumentException("El nombre no debe ser nulo ni contener espacios en blanco");
                }
            }
        }


        private decimal _precio;

        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("El precio debe ser mayor a cero");
                }
                else
                {
                    _precio = value;
                }
            }
        }

        private int _stock;

        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("El stock debe ser mayor a cero");
                }
                else
                {
                    _stock = value;
                }
            }
        }

        private DateTime _fechaRegistro;

        public DateTime FechaRegistro
        {
            get { return _fechaRegistro; }
            set { _fechaRegistro = value; }
        }




    }
}
