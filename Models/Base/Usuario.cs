using System.Text.Json;
namespace ProyectoConsolaObjetos1.Models.Base
{
    /// <summary>
    /// Modelo base para cualquier usuario del sistema TechStore.
    /// Proporciona autenticación, estado de cuenta y permisos básicos.
    /// </summary>
    public class Usuario
    {
        private string _codigo;
        private string _nombre;
        private string _password;
        private bool _bloqueado;

        public Usuario(string codigo, string nombre, string password, bool bloqueado = false)
        {
            _codigo = codigo ?? throw new ArgumentNullException(nameof(codigo));
            _nombre = nombre ?? throw new ArgumentNullException(nameof(nombre));
            _password = password ?? throw new ArgumentNullException(nameof(password));
            _bloqueado = bloqueado;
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

        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La contraseña no puede estar vacía.");
                _password = value;
            }
        }

        public bool Bloqueado
        {
            get { return _bloqueado; }
            set { _bloqueado = value; }
        }

        public bool IniciarSesion(string nombreIngresado, string passwordIngresado)
        {
            if (_bloqueado)
            {
                Console.WriteLine("Cuenta bloqueada. No se puede iniciar sesión.");
                return false;
            }

            if (ValidarCredenciales(nombreIngresado, passwordIngresado))
            {
                Console.WriteLine($"Bienvenido, {_nombre}.");
                return true;
            }

            Console.WriteLine("Credenciales inválidas.");
            return false;
        }

        public virtual void CrearCuentaUsuario()
        {
            Console.WriteLine($"Cuenta creada para el usuario: {_nombre}");
        }

        public virtual void EditarCuentaUsuario(string nuevoNombre, string nuevaPassword)
        {
            Nombre = nuevoNombre;
            Password = nuevaPassword;
            Console.WriteLine("Cuenta actualizada correctamente.");
        }

        public virtual void InactivarCuentaUsuario()
        {
            _bloqueado = true;
            Console.WriteLine($"La cuenta de {_nombre} ha sido inactivada.");
        }

        public virtual void AsignarRol(string rol)
        {
            Console.WriteLine($"Rol '{rol}' asignado a {_nombre}.");
        }

        public bool ValidarNombreUsuario(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre) && nombre == _nombre;
        }

        public bool ValidarCredenciales(string nombre, string password)
        {
            return ValidarNombreUsuario(nombre) && _password == password;
        }

        public void BloquearCuenta()
        {
            _bloqueado = true;
            Console.WriteLine($"La cuenta de {_nombre} ha sido bloqueada.");
        }

        public virtual bool AutorizarOperacion(string operacion)
        {
            return !_bloqueado;
        }

        public virtual string[] ObtenerFuncionesPermitidas()
        {
            return new[] { "IniciarSesion", "EditarCuentaUsuario" };
        }

          public void MostrarInformacion()
        {
            Console.WriteLine($"[USUARIO] Código: {Codigo} | Nombre: {Nombre}");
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
