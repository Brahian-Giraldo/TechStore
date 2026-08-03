using System.Text.Json;
using ProyectoConsolaObjetos1.Models.Base;

namespace ProyectoConsolaObjetos1.Models.Users
{
    /// <summary>
    /// Cliente del sistema TechStore.
    /// Hereda del usuario base y representa al comprador del e-commerce.
    /// </summary>
    public class Cliente : Usuario
    {
        private int _identificacion;
        private string _nombreRazonSocial;
        private int _telefono;
        private string _correo;
        private string _direccion;
        private bool _estado;

        public Cliente(
            string codigo,
            string nombre,
            string password,
            int identificacion,
            string nombreRazonSocial,
            int telefono,
            string correo,
            string direccion,
            bool estado = true)
            : base(codigo, nombre, password)
        {
            _identificacion = identificacion;
            _nombreRazonSocial = nombreRazonSocial ?? throw new ArgumentNullException(nameof(nombreRazonSocial));
            _telefono = telefono;
            _correo = correo ?? throw new ArgumentNullException(nameof(correo));
            _direccion = direccion ?? throw new ArgumentNullException(nameof(direccion));
            _estado = estado;
        }

        public int Identificacion
        {
            get { return _identificacion; }
            set { _identificacion = value; }
        }

        public string NombreRazonSocial
        {
            get { return _nombreRazonSocial; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La razón social no puede estar vacía.");
                _nombreRazonSocial = value;
            }
        }

        public int Telefono
        {
            get { return _telefono; }
            set { _telefono = value; }
        }

        public string Correo
        {
            get { return _correo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El correo no puede estar vacío.");
                _correo = value;
            }
        }

        public string Direccion
        {
            get { return _direccion; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La dirección no puede estar vacía.");
                _direccion = value;
            }
        }

        public bool Estado
        {
            get { return _estado; }
            set { _estado = value; }
        }

        public void MostrarInformacion()
        {
            Console.WriteLine($"[CLIENTE] Código: {Codigo} | Nombre: {Nombre} | RazonSocial: {_nombreRazonSocial} | Correo: {_correo}");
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
