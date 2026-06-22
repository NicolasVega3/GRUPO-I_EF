using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace LibreriaHeladeria
{
    public class GestorDatos
    {
        // ==========================================
        // 1. LISTAS PARALELAS Y ARCHIVOS
        // ==========================================
        public static List<string> cliDNI = new List<string>();
        public static List<string> cliNombres = new List<string>();
        public static List<string> cliApellidos = new List<string>();
        public static List<string> cliCorreos = new List<string>();
        public static List<string> cliTelefonos = new List<string>();
        public static List<string> cliUsuarios = new List<string>();
        public static List<string> cliClaves = new List<string>();

        public static List<string> venNombres = new List<string>();
        public static List<string> venDNI = new List<string>();
        public static List<string> venUsuarios = new List<string>();
        public static List<string> venDetalles = new List<string>();
        public static List<string> venTiposPago = new List<string>();
        public static List<double> venTotales = new List<double>();
        public static List<double> venVueltos = new List<double>();

        static string archivoClientes = "clientes.txt";
        static string archivoVentas = "ventas.txt";

        // ==========================================
        // 2. INVENTARIO GLOBAL Y CATÁLOGO
        // ==========================================
        public static double fudge_g = 2400, manjar_g = 2400, fresa_g = 3000;
        public static double oreo_g = 8000, sublime_g = 5000, mym_g = 6000;
        public static int conos_u = 360, vasos_u = 420, servilletas_u = 21600;
        public static double vainilla_ml = 8000, chocolate_ml = 8000;

        public static string[] nomHelados = {
        "McFlurry de Oreo", "McFlurry de M&M", "McFlurry de Sublime",
        "Sundae de Fresa", "Sundae de Fudge", "Sundae de Manjar",
        "Cono de Chocolate", "Cono de Vainilla", "Cono Combinado",
        "Super Cono Chocolate", "Super Cono Vainilla", "Super Cono Combinado"
    };
        public static double[] precHelados = {
        7.90, 8.50, 8.50, 5.90, 5.90, 5.90, 2.90, 2.90, 2.90, 3.50, 3.50, 3.50
    };

        // ==========================================
        // 3. LÓGICA DE INVENTARIO
        // ==========================================
        public static int Minimo(int a, int b, int c = 999999, int d = 999999, int e = 999999)
        {
            int min = a;
            if (b < min) min = b;
            if (c < min) min = c;
            if (d < min) min = d;
            if (e < min) min = e;
            return min;
        }

        public static int ObtenerStockMaximo(int i)
        {
            switch (i)
            {
                case 0: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(fudge_g / 29), (int)(oreo_g / 29));
                case 1: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(manjar_g / 29), (int)(mym_g / 1));
                case 2: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(fudge_g / 29), (int)(sublime_g / 8));
                case 3: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(fresa_g / 29));
                case 4: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(fudge_g / 29));
                case 5: return Minimo(vasos_u, servilletas_u, (int)(vainilla_ml / 150), (int)(manjar_g / 29));
                case 6: return Minimo(conos_u, servilletas_u, (int)(chocolate_ml / 75));
                case 7: return Minimo(conos_u, servilletas_u, (int)(vainilla_ml / 75));
                case 8: return Minimo(conos_u, servilletas_u, (int)(vainilla_ml / 37.5), (int)(chocolate_ml / 37.5));
                case 9: return Minimo(conos_u, servilletas_u, (int)(chocolate_ml / 90));
                case 10: return Minimo(conos_u, servilletas_u, (int)(vainilla_ml / 90));
                case 11: return Minimo(conos_u, servilletas_u, (int)(vainilla_ml / 45), (int)(chocolate_ml / 45));
                default: return 0;
            }
        }

        public static bool DescontarInventario(int i, int cantidad)
        {
            if (ObtenerStockMaximo(i) >= cantidad)
            {
                switch (i)
                {
                    case 0: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; fudge_g -= 29 * cantidad; oreo_g -= 29 * cantidad; break;
                    case 1: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; manjar_g -= 29 * cantidad; mym_g -= 1 * cantidad; break;
                    case 2: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; fudge_g -= 29 * cantidad; sublime_g -= 8 * cantidad; break;
                    case 3: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; fresa_g -= 29 * cantidad; break;
                    case 4: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; fudge_g -= 29 * cantidad; break;
                    case 5: vasos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 150 * cantidad; manjar_g -= 29 * cantidad; break;
                    case 6: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; chocolate_ml -= 75 * cantidad; break;
                    case 7: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 75 * cantidad; break;
                    case 8: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 37.5 * cantidad; chocolate_ml -= 37.5 * cantidad; break;
                    case 9: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; chocolate_ml -= 90 * cantidad; break;
                    case 10: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 90 * cantidad; break;
                    case 11: conos_u -= 1 * cantidad; servilletas_u -= 1 * cantidad; vainilla_ml -= 45 * cantidad; chocolate_ml -= 45 * cantidad; break;
                }
                return true;
            }
            return false;
        }

        // ==========================================
        // 4. MANEJO DE ARCHIVOS
        // ==========================================
        public static void GuardarDatos()
        {
            List<string> lineasClientes = new List<string>();
            for (int i = 0; i < cliDNI.Count; i++)
            {
                lineasClientes.Add($"{cliDNI[i]}|{cliNombres[i]}|{cliApellidos[i]}|{cliCorreos[i]}|{cliTelefonos[i]}|{cliUsuarios[i]}|{cliClaves[i]}");
            }
            File.WriteAllLines(archivoClientes, lineasClientes);

            List<string> lineasVentas = new List<string>();
            for (int i = 0; i < venDNI.Count; i++)
            {
                string detalleLimpio = venDetalles[i].Replace("\n", " / ");
                lineasVentas.Add($"{venNombres[i]}|{venDNI[i]}|{venUsuarios[i]}|{detalleLimpio}|{venTiposPago[i]}|{venTotales[i]}|{venVueltos[i]}");
            }
            File.WriteAllLines(archivoVentas, lineasVentas);
        }

        public static void CargarDatos()
        {
            if (File.Exists(archivoClientes))
            {
                string[] lineas = File.ReadAllLines(archivoClientes);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split('|');
                    if (datos.Length == 7)
                    {
                        cliDNI.Add(datos[0]); cliNombres.Add(datos[1]); cliApellidos.Add(datos[2]);
                        cliCorreos.Add(datos[3]); cliTelefonos.Add(datos[4]); cliUsuarios.Add(datos[5]);
                        cliClaves.Add(datos[6]);
                    }
                }
            }
            if (File.Exists(archivoVentas))
            {
                string[] lineas = File.ReadAllLines(archivoVentas);
                foreach (string linea in lineas)
                {
                    string[] datos = linea.Split('|');
                    if (datos.Length == 7)
                    {
                        venNombres.Add(datos[0]); venDNI.Add(datos[1]); venUsuarios.Add(datos[2]);
                        venDetalles.Add(datos[3]); venTiposPago.Add(datos[4]);
                        venTotales.Add(double.Parse(datos[5])); venVueltos.Add(double.Parse(datos[6]));
                    }
                }
            }
        }

        public static void Generar50RegistrosSimulados()
        {
            for (int i = 1; i <= 50; i++)
            {
                venNombres.Add($"Cliente Ficticio {i}");
                venDNI.Add($"000000{i.ToString("D2")}");
                venUsuarios.Add($"usuario{i}");
                venDetalles.Add($"- McFlurry de Oreo x1");
                venTiposPago.Add(i % 2 == 0 ? "Tarjeta" : "Efectivo");
                venTotales.Add(7.90);
                venVueltos.Add(0);
            }
            GuardarDatos();
        }

        // ==========================================
        // 5. VALIDACIONES
        // ==========================================
        public static string ValidarSoloLetras(string campo)
        {
            string input;
            bool esValido;
            do
            {
                esValido = true;
                Console.Write($"{campo} (Solo letras): ");
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Error: El campo no puede estar vacío.");
                    esValido = false;
                    continue;
                }
                foreach (char c in input) { if (!char.IsLetter(c) && c != ' ') esValido = false; }
                if (!esValido) Console.WriteLine("Error: Ingrese únicamente letras.");
            } while (!esValido);
            return input;
        }

        public static string ValidarNumerosExactos(string campo, int cantidad)
        {
            string input;
            bool esValido;
            do
            {
                esValido = true;
                Console.Write($"{campo} ({cantidad} dígitos): ");
                input = Console.ReadLine();

                if (input.Length != cantidad) esValido = false;
                foreach (char c in input) { if (!char.IsDigit(c)) esValido = false; }
                if (!esValido) Console.WriteLine($"Error: Debe contener exactamente {cantidad} números.");
            } while (!esValido);
            return input;
        }

        public static string ValidarNumerosMaximos(string campo, int max)
        {
            string input;
            bool esValido;
            do
            {
                esValido = true;
                Console.Write($"{campo} (Máx {max} dígitos): ");
                input = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(input) || input.Length > max) esValido = false;
                foreach (char c in input) { if (!char.IsDigit(c)) esValido = false; }
                if (!esValido) Console.WriteLine($"Error: Ingrese un máximo de {max} números.");
            } while (!esValido);
            return input;
        }
    }

}
