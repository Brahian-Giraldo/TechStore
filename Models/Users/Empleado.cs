using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Base;

namespace ProyectoConsolaObjetos1.Models.Users
{
    /// <summary>
    /// Empleado del sistema TechStore.
    /// Hereda de Usuario y representa el personal operativo de la tienda.
    /// </summary>
    public class Empleado : Usuario
    {
        private string _numeroEmpleado;
        private string _puesto;
        private decimal _salario;

        public Empleado(
            string codigo,
            string nombre,
            string password,
            string numeroEmpleado,
            string puesto,
            decimal salario)
            : base(codigo, nombre, password)
        {
            _numeroEmpleado = numeroEmpleado ?? throw new ArgumentNullException(nameof(numeroEmpleado));
            _puesto = puesto ?? throw new ArgumentNullException(nameof(puesto));
            _salario = salario;
        }

        public string NumeroEmpleado
        {
            get { return _numeroEmpleado; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de empleado no puede estar vacío.");
                _numeroEmpleado = value;
            }
        }

        public string Puesto
        {
            get { return _puesto; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El puesto no puede estar vacío.");
                _puesto = value;
            }
        }

        public decimal Salario
        {
            get { return _salario; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(value), "El salario no puede ser negativo.");
                _salario = value;
            }
        }

        public override string[] ObtenerFuncionesPermitidas()
        {
            return new[] { "RegistrarVenta", "GestionarInventario", "ConsultarClientes" };
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"[EMPLEADO] Código: {Codigo} | Nombre: {Nombre} | Puesto: {_puesto} | Salario: {_salario:C}");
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
