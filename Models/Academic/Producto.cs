namespace ProyectoConsolaObjetos1.Models.Academic
{
    /// <summary>
    /// Producto del catálogo de TechStore.
    /// Puede existir de forma independiente y agregarse a ventas.
    /// </summary>
    public class Producto
    {
        private string _codigo;
        private string _nombre;
        private decimal _precio;
        private int _stock;

        public Producto(string codigo, string nombre, decimal precio, int stock)
        {
            _codigo = codigo ?? throw new ArgumentNullException(nameof(codigo));
            _nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
            _precio = precio;
            _stock = stock;
        }

        public string Codigo
        {
            get { return _codigo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código no puede estar vacío.");
                _codigo = value;
            }
        }

        public string Nombre
        {
            get { return _nombre; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                _nombre = value;
            }
        }

        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "El precio no puede ser negativo.");
                _precio = value;
            }
        }

        public int Stock
        {
            get { return _stock; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "El stock no puede ser negativo.");
                _stock = value;
            }
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"   - Producto [{_codigo}]: {_nombre} | Precio: {_precio:C} | Stock: {_stock}");
        }
    }
}
