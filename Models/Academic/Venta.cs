using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Users;

namespace ProyectoConsolaObjetos1.Models.Academic
{
    /// <summary>
    /// Venta de TechStore.
    /// Agrega un producto, un empleado y una lista de clientes asociados.
    /// </summary>
    public class Venta
    {
        private string _codigoVenta;
        private string _fecha;
        private string _metodoPago;

        private Producto? _producto;
        private Empleado? _empleado;
        private readonly List<Cliente> _clientes;

        public Venta(string codigoVenta, string fecha, string metodoPago)
        {
            _codigoVenta = codigoVenta;
            _fecha = fecha;
            _metodoPago = metodoPago;
            _clientes = new List<Cliente>();
        }

        public Venta(string codigoVenta, string fecha, string metodoPago, Producto producto, Empleado empleado)
            : this(codigoVenta, fecha, metodoPago)
        {
            _producto = producto;
            _empleado = empleado;
        }

        public string CodigoVenta
        {
            get { return _codigoVenta; }
            set { _codigoVenta = value; }
        }

        public string Fecha
        {
            get { return _fecha; }
            set { _fecha = value; }
        }

        public string MetodoPago
        {
            get { return _metodoPago; }
            set { _metodoPago = value; }
        }

        public Producto? Producto
        {
            get { return _producto; }
            set { _producto = value; }
        }

        public Empleado? Empleado
        {
            get { return _empleado; }
            set { _empleado = value; }
        }

        public IReadOnlyList<Cliente> Clientes => _clientes.AsReadOnly();

        public void AgregarCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente));

            if (!_clientes.Contains(cliente))
            {
                _clientes.Add(cliente);
            }
        }

        public void MostrarDetallesVenta()
        {
            Console.WriteLine($"\n==========================================");
            Console.WriteLine($"VENTA: [{_codigoVenta}] | Fecha: {_fecha} | Pago: {_metodoPago}");
            Console.WriteLine($"==========================================");

            Console.WriteLine("\n-- Producto asociado --");
            if (_producto != null)
                _producto.MostrarInformacion();
            else
                Console.WriteLine("   No hay producto asignado.");

            Console.WriteLine("\n-- Empleado asociado --");
            if (_empleado != null)
                _empleado.MostrarInformacion();
            else
                Console.WriteLine("   No hay empleado asignado.");

            Console.WriteLine("\n-- Clientes asociados --");
            if (_clientes.Count > 0)
            {
                foreach (var cliente in _clientes)
                {
                    cliente.MostrarInformacion();
                }
            }
            else
            {
                Console.WriteLine("   No hay clientes asociados.");
            }
        }

        public void SaveToJson(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty.", nameof(filePath));

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(filePath, JsonSerializer.Serialize(this, this.GetType(), options));
        }
    }
}
