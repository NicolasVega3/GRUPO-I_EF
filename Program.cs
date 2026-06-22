using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibreriaHeladeria;

namespace FUNDAMENTOS_EF
{
    public class Program
    {
        static void Main(string[] args)
        {
            {
                GestorDatos.CargarDatos();

                if (GestorDatos.venUsuarios.Count == 0)
                {
                    GestorDatos.Generar50RegistrosSimulados();
                }

                bool salir = false;

                while (!salir)
                {
                    Console.Clear();
                    Console.WriteLine("=======================================");
                    Console.WriteLine("   SISTEMA DE GESTIÓN DE HELADERÍA");
                    Console.WriteLine("=======================================");
                    Console.WriteLine("1. Iniciar sesión (Cliente / Admin)");
                    Console.WriteLine("2. Registrar nuevo cliente");
                    Console.WriteLine("3. Ver catálogo de helados (Invitado)");
                    Console.WriteLine("4. Recuperar contraseña");
                    Console.WriteLine("5. Salir del sistema");
                    Console.Write("Seleccione una opción: ");

                    string opcion = Console.ReadLine();

                    switch (opcion)
                    {
                        case "1": IniciarSesion(); break;
                        case "2": RegistrarCliente(); break;
                        case "3": MostrarCatalogoInvitado(); break;
                        case "4": RecuperarContrasena(); break;
                        case "5":
                            Console.WriteLine("Iniciando guardado de archivos...");
                            Console.WriteLine("Archivo clientes.txt actualizado");
                            Console.WriteLine("Archivo ventas.txt actualizad");
                            GestorDatos.GuardarDatos();
                            salir = true;
                            break;
                        default:
                            Console.WriteLine("Error: Opción inválida. Presione Enter para reintentar...");
                            Console.ReadLine();
                            break;
                    }
                }
            }

            static void RegistrarCliente()
            {
                Console.Clear();
                Console.WriteLine("=== REGISTRO DE CLIENTE ===");
                Console.WriteLine("[Presione ESC para cancelar y volver al menú, o presione ENTER para continuar]");

                ConsoleKeyInfo tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.Escape) return;

                Console.Clear();
                Console.WriteLine("=== REGISTRO DE CLIENTE ===");

                string dni = GestorDatos.ValidarNumerosExactos("DNI", 8);
                string nombres = GestorDatos.ValidarSoloLetras("Nombres");
                string apellidos = GestorDatos.ValidarSoloLetras("Apellidos");

                Console.Write("Correo electrónico: ");
                string correo = Console.ReadLine();

                string telefono = GestorDatos.ValidarNumerosMaximos("Teléfono", 9);

                Console.Write("Nombre de usuario (Sin espacios): ");
                string usuario = Console.ReadLine();

                Console.Write("Contraseña: ");
                string clave = Console.ReadLine();

                GestorDatos.cliDNI.Add(dni); GestorDatos.cliNombres.Add(nombres);
                GestorDatos.cliApellidos.Add(apellidos); GestorDatos.cliCorreos.Add(correo);
                GestorDatos.cliTelefonos.Add(telefono); GestorDatos.cliUsuarios.Add(usuario);
                GestorDatos.cliClaves.Add(clave);

                GestorDatos.GuardarDatos();

                Console.WriteLine("\n¡Registro exitoso! Presione Enter...");
                Console.ReadLine();
            }

            static void IniciarSesion()
            {
                Console.Clear();
                Console.WriteLine("=== INICIO DE SESIÓN ===");
                Console.WriteLine("[Presione ESC si entró por accidente y desea volver al menú, o presione ENTER para continuar]");

                ConsoleKeyInfo tecla = Console.ReadKey(true);
                if (tecla.Key == ConsoleKey.Escape) return;

                Console.Clear();
                Console.WriteLine("=== INICIO DE SESIÓN ===");
                Console.Write("Usuario: ");
                string user = Console.ReadLine();
                Console.Write("Contraseña: ");
                string pass = Console.ReadLine();

                if (user == "GERENTECDP" && pass == "11241")
                {
                    MenuAdministrador();
                }
                else
                {
                    int indiceUsuario = GestorDatos.cliUsuarios.IndexOf(user);

                    if (indiceUsuario != -1 && GestorDatos.cliClaves[indiceUsuario] == pass)
                    {
                        // AQUÍ ESTÁ EL CAMBIO: Ahora llama al proceso de compra completo
                        MenuCliente(indiceUsuario);
                    }
                    else
                    {
                        Console.WriteLine("\nCredenciales incorrectas. Presione Enter...");
                        Console.ReadLine();
                    }
                }
            }

            // ==========================================
            // FUNCIONES DEL CLIENTE Y COMPRA
            // ==========================================
            static void MenuCliente(int indiceCliente)
            {
                string detallesCarrito = "";
                double totalCarrito = 0;
                bool comprando = true;

                while (comprando)
                {
                    Console.Clear();
                    Console.WriteLine($"¡Bienvenido {GestorDatos.cliNombres[indiceCliente]}!");
                    Console.WriteLine("*********************************************");
                    Console.WriteLine("* ¿CON QUÉ HELADO DESEA ENDULZAR SU DÍA? *");
                    Console.WriteLine("*********************************************\n");

                    for (int i = 0; i < GestorDatos.nomHelados.Length; i++)
                    {
                        int stock = GestorDatos.ObtenerStockMaximo(i);
                        Console.WriteLine($"{i + 1}. {GestorDatos.nomHelados[i]} - S/{GestorDatos.precHelados[i]:F2} - Stock: {stock}");
                    }

                    Console.Write("\nSeleccione el número del helado (o escriba 0 para cancelar): ");
                    string seleccion = Console.ReadLine();

                    if (seleccion == "0")
                    {
                        return; // Permite cancelar la compra
                    }

                    if (int.TryParse(seleccion, out int indHelado) && indHelado >= 1 && indHelado <= 12)
                    {
                        indHelado -= 1; // Ajuste de índice

                        Console.Write("¿Cuántos desea comprar?: ");
                        if (int.TryParse(Console.ReadLine(), out int cantidad) && cantidad > 0)
                        {
                            if (GestorDatos.DescontarInventario(indHelado, cantidad))
                            {
                                detallesCarrito += $"- {GestorDatos.nomHelados[indHelado]} x{cantidad}\n";
                                totalCarrito += (GestorDatos.precHelados[indHelado] * cantidad);
                                Console.WriteLine("¡Agregado con éxito!");
                            }
                            else
                            {
                                Console.WriteLine("Stock insuficiente de ingredientes para preparar esta cantidad.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Cantidad inválida.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Opción inválida.");
                    }

                    Console.Write("\n¿Desea agregar otro helado? (S/N): ");
                    if (Console.ReadLine().ToUpper() != "S")
                    {
                        if (totalCarrito > 0)
                        {
                            Console.Write("¿Desea proceder al pago? (S/N): ");
                            if (Console.ReadLine().ToUpper() == "S")
                            {
                                ProcesarPago(indiceCliente, detallesCarrito, totalCarrito);
                            }
                        }
                        comprando = false;
                    }
                }
            }

            static void ProcesarPago(int indiceCli, string detalles, double total)
            {
                Console.Clear();
                Console.WriteLine($"Total a pagar: S/ {total:F2}");
                Console.WriteLine("1. Tarjeta");
                Console.WriteLine("2. Efectivo");
                Console.Write("Seleccione método de pago: ");
                string metodo = Console.ReadLine();

                double vuelto = 0;
                string tipoPago = "";
                double montoEntregado = total;

                if (metodo == "1")
                {
                    tipoPago = "Tarjeta";
                    vuelto = 0;
                }
                else if (metodo == "2")
                {
                    tipoPago = "Efectivo";
                    bool pagoCorrecto = false;
                    while (!pagoCorrecto)
                    {
                        Console.Write("Ingrese monto entregado: S/ ");
                        if (double.TryParse(Console.ReadLine(), out montoEntregado))
                        {
                            if (montoEntregado >= total)
                            {
                                vuelto = montoEntregado - total;
                                pagoCorrecto = true;
                            }
                            else Console.WriteLine("El monto es insuficiente.");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Método inválido. Cancelando...");
                    Console.ReadLine();
                    return;
                }

                // Registrar venta usando la Biblioteca
                string nombreCompleto = GestorDatos.cliNombres[indiceCli] + " " + GestorDatos.cliApellidos[indiceCli];
                GestorDatos.venNombres.Add(nombreCompleto);
                GestorDatos.venDNI.Add(GestorDatos.cliDNI[indiceCli]);
                GestorDatos.venUsuarios.Add(GestorDatos.cliUsuarios[indiceCli]);
                GestorDatos.venDetalles.Add(detalles);
                GestorDatos.venTiposPago.Add(tipoPago);
                GestorDatos.venTotales.Add(total);
                GestorDatos.venVueltos.Add(vuelto);

                GestorDatos.GuardarDatos();

                GenerarFactura(indiceCli, detalles, tipoPago, total, montoEntregado, vuelto);
            }

            static void GenerarFactura(int indiceCli, string detalles, string tipoPago, double total, double entregado, double vuelto)
            {
                Console.Clear();
                Console.WriteLine("=================================");
                Console.WriteLine("       FACTURA DE COMPRA");
                Console.WriteLine("=================================");
                Console.WriteLine($"Usuario: {GestorDatos.cliUsuarios[indiceCli]}");
                Console.WriteLine($"DNI: {GestorDatos.cliDNI[indiceCli]}");
                Console.WriteLine("\nHelados:");
                Console.Write(detalles);
                Console.WriteLine($"\nTipo de Pago: {tipoPago}");
                Console.WriteLine($"Total: S/{total:F2}");

                if (tipoPago == "Efectivo") Console.WriteLine($"Monto Entregado: S/{entregado:F2}");
                Console.WriteLine($"Vuelto: S/{vuelto:F2}");

                Console.WriteLine("\nGracias por su compra.");
                Console.WriteLine("=================================");
                Console.WriteLine("\nPresione Enter para continuar...");
                Console.ReadLine();
            }

            // ==========================================
            // FUNCIONES DE VISTA Y GERENTE
            // ==========================================
            static void MenuAdministrador()
            {
                bool salirAdmin = false;
                while (!salirAdmin)
                {
                    Console.Clear();
                    Console.WriteLine("=== PANEL DE ADMINISTRADOR ===");
                    Console.WriteLine("1. Ver Inventario y Stock");
                    Console.WriteLine($"2. Ver Historial de Ventas ({GestorDatos.venDNI.Count} registros)");
                    Console.WriteLine("3. Salir");
                    Console.Write("Opción: ");

                    string op = Console.ReadLine();
                    if (op == "1")
                    {
                        // AQUÍ ESTÁ EL CAMBIO: El gerente ya puede ver el stock
                        Console.Clear();
                        Console.WriteLine("=== STOCK ACTUAL DE INGREDIENTES ===");
                        Console.WriteLine($"Vainilla: {GestorDatos.vainilla_ml} ml");
                        Console.WriteLine($"Chocolate: {GestorDatos.chocolate_ml} ml");
                        Console.WriteLine($"Fudge: {GestorDatos.fudge_g} g");
                        Console.WriteLine($"Manjar: {GestorDatos.manjar_g} g");
                        Console.WriteLine($"Fresa: {GestorDatos.fresa_g} g");
                        Console.WriteLine($"Oreo: {GestorDatos.oreo_g} g");
                        Console.WriteLine($"M&M: {GestorDatos.mym_g} g");
                        Console.WriteLine($"Sublime: {GestorDatos.sublime_g} g");
                        Console.WriteLine($"Vasos: {GestorDatos.vasos_u} und");
                        Console.WriteLine($"Conos: {GestorDatos.conos_u} und");
                        Console.WriteLine($"Servilletas: {GestorDatos.servilletas_u} und");
                        Console.WriteLine("\nPresione Enter para volver...");
                        Console.ReadLine();
                    }
                    else if (op == "2")
                    {
                        Console.Clear();
                        Console.WriteLine("=== HISTORIAL DE VENTAS ===");
                        double total = 0;
                        for (int i = 0; i < GestorDatos.venDNI.Count; i++)
                        {
                            Console.WriteLine($"Cliente: {GestorDatos.venNombres[i]} | Pago: {GestorDatos.venTiposPago[i]} | Total: S/{GestorDatos.venTotales[i]:F2}");
                            Console.WriteLine($"Detalle: {GestorDatos.venDetalles[i].Replace(" / ", "\n")}");
                            Console.WriteLine("----------------------------------");
                            total += GestorDatos.venTotales[i];
                        }
                        Console.WriteLine($"TOTAL ACUMULADO: S/ {total:F2}");
                        Console.ReadLine();
                    }
                    else if (op == "3") salirAdmin = true;
                }
            }

            static void MostrarCatalogoInvitado()
            {
                Console.Clear();
                Console.WriteLine("=== CATÁLOGO DE HELADOS (MODO INVITADO) ===");
                for (int i = 0; i < GestorDatos.nomHelados.Length; i++)
                {
                    Console.WriteLine($"- {GestorDatos.nomHelados[i]}: S/{GestorDatos.precHelados[i]:F2}");
                }
                Console.WriteLine("\nPara comprar, por favor regístrese e inicie sesión.");
                Console.WriteLine("Presione Enter para regresar...");
                Console.ReadLine();
            }

            static void RecuperarContrasena()
            {
                Console.Clear();
                Console.WriteLine("=== RECUPERACIÓN DE CONTRASEÑA ===");
                Console.Write("Ingrese su DNI registrado: ");
                string dniBusqueda = Console.ReadLine();

                int indice = GestorDatos.cliDNI.IndexOf(dniBusqueda);
                if (indice != -1)
                {
                    Console.WriteLine($"\nUsuario encontrado: {GestorDatos.cliUsuarios[indice]}");
                    Console.WriteLine($"Su contraseña es: {GestorDatos.cliClaves[indice]}");
                }
                else Console.WriteLine("\nError: DNI no encontrado en el sistema.");

                Console.WriteLine("Presione Enter para regresar...");
                Console.ReadLine();
            }
        }
    }
}
