using ProyectoConsolaObjetos1.Models.Academic;
using ProyectoConsolaObjetos1.Models.Details;
using ProyectoConsolaObjetos1.Models.Users;
using ProyectoConsolaObjetos1.Models.Base;

namespace ProyectoConsolaObjetos1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("=========================================================");
            Console.WriteLine("     TECHSTORE DEMOSTRACIÓN DE FUNCIONALIDADES");
            Console.WriteLine("=========================================================\n");

            Console.WriteLine(">>> 1. CREANDO CLIENTES Y EMPLEADOS");
            Cliente cliente1 = new Cliente("CLI-001", "Ana López", "pass123", 101, "Ana López S.A.", 300123456, "ana@techstore.com", "Calle 10 #20-30");
            Cliente cliente2 = new Cliente("CLI-002", "Carlos Ruiz", "pass456", 102, "Carlos Ruiz Ltda.", 300654321, "carlos@techstore.com", "Av. Siempre Viva 123");
            Usuario usuario1 = new Usuario("USR-001", "María Hernández", "usr123");

            Empleado empleado1 = new Empleado("EMP-001", "Laura Gómez", "emp123", "EMP-9901", "Ejecutiva de ventas", 2500000m);

            cliente1.MostrarInformacion();
            cliente2.MostrarInformacion();
            empleado1.MostrarInformacion();
            usuario1.MostrarInformacion();

            Console.WriteLine("\n>>> 2. CREANDO PRODUCTOS");
            Producto prodLaptop = new Producto("PROD-001", "Laptop Gamer", 4200000m, 15);
            Producto prodCelular = new Producto("PROD-002", "Smartphone X", 1800000m, 40);
            Producto prodAudifonos = new Producto("PROD-003", "Audífonos Pro", 350000m, 60);

            prodLaptop.MostrarInformacion();
            prodCelular.MostrarInformacion();
            prodAudifonos.MostrarInformacion();

            Console.WriteLine("\n>>> 3. GESTIONANDO CLIENTES Y PRODUCTOS");
            GestionarCliente gestorClientes = new GestionarCliente();
            gestorClientes.CrearCliente(cliente1);
            gestorClientes.CrearCliente(cliente2);

            GestionarProducto gestorProductos = new GestionarProducto();
            gestorProductos.CrearProducto(prodLaptop);
            gestorProductos.CrearProducto(prodCelular);
            gestorProductos.CrearProducto(prodAudifonos);

            Console.WriteLine($"Clientes registrados: {gestorClientes.ListarClientes().Count}");
            Console.WriteLine($"Productos registrados: {gestorProductos.ListarProductos().Count}");

            Console.WriteLine("\n>>> 4. REGISTRANDO UNA VENTA");
            Venta venta1 = new Venta("VEN-001", "2026-07-30", "Tarjeta Crédito", prodLaptop, empleado1);
            venta1.AgregarCliente(cliente1);


            GestionarVenta gestorVentas = new GestionarVenta();
            gestorVentas.CrearVenta(venta1);
            gestorVentas.GenerarComprobante("VEN-001");
            venta1.MostrarDetallesVenta();

            
            // ----------------------------------------------------
            // 5. JSON EXPORT
            // ----------------------------------------------------
            Console.WriteLine("\n>>> 5. EXPORTING DATA TO JSON");

            cliente1.SaveToJson("output/cliente1.json");
            empleado1.SaveToJson("output/empleado1.json");
            venta1.SaveToJson("output/venta1.json");
            gestorVentas.SaveToJson("output/gestor_ventas.json");
            prodLaptop.SaveToJson("output/prod_laptop.json");
            gestorProductos.SaveToJson("output/gestor_productos.json");
            gestorClientes.SaveToJson("output/gestor_clientes.json");
            usuario1.SaveToJson("output/Usuario1.json");

            Console.WriteLine("   Exported cliente1, empleado1, venta1, gestorVentas, prodLaptop, gestorProductos, gestorClientes, usuario1 to JSON files in 'output' directory.");

            Console.WriteLine("\n=========================================================");
            Console.WriteLine("    DEMOSTRACIÓN COMPLETADA CORRECTAMENTE");
            Console.WriteLine("=========================================================");
        }
    }
}