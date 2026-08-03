using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Users;

namespace ProyectoConsolaObjetos1.Models.Details
{
    /// <summary>
    /// Gestiona el registro de clientes en TechStore.
    /// Permite crear, listar, actualizar y buscar clientes.
    /// </summary>
    public class GestionarCliente
    {
        private readonly List<Cliente> _clientes;

        public GestionarCliente()
        {
            _clientes = new List<Cliente>();
        }

        public void CrearCliente(Cliente cliente)
        {
            if (cliente == null)
                throw new ArgumentNullException(nameof(cliente));

            _clientes.Add(cliente);
        }

        public void ActualizarCliente(string codigo, string nuevoNombre, string nuevaDireccion)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Codigo == codigo);
            if (cliente == null)
                throw new InvalidOperationException("Cliente no encontrado.");

            cliente.Nombre = nuevoNombre;
            cliente.Direccion = nuevaDireccion;
        }

        public Cliente? BuscarCliente(string codigo)
        {
            return _clientes.FirstOrDefault(c => c.Codigo == codigo);
        }

        public void EliminarCliente(string codigo)
        {
            var cliente = _clientes.FirstOrDefault(c => c.Codigo == codigo);
            if (cliente == null)
                throw new InvalidOperationException("Cliente no encontrado.");

            _clientes.Remove(cliente);
        }

        public IReadOnlyList<Cliente> ListarClientes()
        {
            return _clientes.AsReadOnly();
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
