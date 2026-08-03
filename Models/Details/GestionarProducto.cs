using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Academic;

namespace ProyectoConsolaObjetos1.Models.Details
{
    /// <summary>
    /// Gestiona el catálogo de productos de TechStore.
    /// Permite crear, actualizar, buscar y eliminar productos.
    /// </summary>
    public class GestionarProducto
    {
        private readonly List<Producto> _productos;

        public GestionarProducto()
        {
            _productos = new List<Producto>();
        }

        public void CrearProducto(Producto producto)
        {
            if (producto == null)
                throw new ArgumentNullException(nameof(producto));

            _productos.Add(producto);
        }

        public void ActualizarProducto(string codigo, string nuevoNombre, decimal nuevoPrecio, int nuevoStock)
        {
            var producto = _productos.FirstOrDefault(p => p.Codigo == codigo);
            if (producto == null)
                throw new InvalidOperationException("Producto no encontrado.");

            producto.Nombre = nuevoNombre;
            producto.Precio = nuevoPrecio;
            producto.Stock = nuevoStock;
        }

        public Producto? BuscarProducto(string codigo)
        {
            return _productos.FirstOrDefault(p => p.Codigo == codigo);
        }

        public void EliminarProducto(string codigo)
        {
            var producto = _productos.FirstOrDefault(p => p.Codigo == codigo);
            if (producto == null)
                throw new InvalidOperationException("Producto no encontrado.");

            _productos.Remove(producto);
        }

        public IReadOnlyList<Producto> ListarProductos()
        {
            return _productos.AsReadOnly();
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
