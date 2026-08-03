using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Users;

namespace ProyectoConsolaObjetos1.Models.Academic
{
    /// <summary>
    /// Clase de soporte para gestionar ventas del negocio TechStore.
    /// Coordina la relación entre productos, clientes y empleados.
    /// </summary>
    public class GestionarVenta
    {
        private readonly List<Venta> _ventas;

        public GestionarVenta()
        {
            _ventas = new List<Venta>();
        }

        public void CrearVenta(Venta venta)
        {
            if (venta == null)
                throw new ArgumentNullException(nameof(venta));

            _ventas.Add(venta);
        }

        public void GenerarComprobante(string codigoVenta)
        {
            var venta = _ventas.FirstOrDefault(v => v.CodigoVenta == codigoVenta);
            if (venta == null)
                throw new InvalidOperationException("Venta no encontrada.");

            Console.WriteLine($"Comprobante generado para la venta {codigoVenta}.");
        }

        public Venta? BuscarVenta(string codigoVenta)
        {
            return _ventas.FirstOrDefault(v => v.CodigoVenta == codigoVenta);
        }

        public IReadOnlyList<Venta> ListarVentas()
        {
            return _ventas.AsReadOnly();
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
