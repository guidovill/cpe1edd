using System;
using System.Globalization;

public record Socio(string Cedula, string Nombre, string Cargo);

public struct Aporte
{
    public int Id { get; }
    public string CedulaSocio { get; }
    public decimal Monto { get; }
    public DateTime Fecha { get; }
    public string Concepto { get; }

    public Aporte(
        int id,
        string cedulaSocio,
        decimal monto,
        DateTime fecha,
        string concepto)
    {
        Id = id;
        CedulaSocio = cedulaSocio;
        Monto = monto;
        Fecha = fecha;
        Concepto = concepto;
    }
}

public class RegistroAportes
{
    private readonly Socio[] socios = new Socio[100];
    private readonly Aporte[] aportes = new Aporte[200];

    private int totalSocios = 0;
    private int totalAportes = 0;

    public bool RegistrarSocio(string cedula, string nombre, string cargo)
    {
        if (BuscarSocioPorCedula(cedula) != null || totalSocios == socios.Length)
        {
            return false;
        }

        socios[totalSocios] = new Socio(cedula, nombre, cargo);
        totalSocios++;

        return true;
    }

    public bool RegistrarAporte(
        string cedulaSocio,
        decimal monto,
        DateTime fecha,
        string concepto)
    {
        if (BuscarSocioPorCedula(cedulaSocio) == null || totalAportes == aportes.Length)
        {
            return false;
        }

        int id = totalAportes + 1;

        aportes[totalAportes] = new Aporte(
            id,
            cedulaSocio,
            monto,
            fecha,
            concepto);

        totalAportes++;

        return true;
    }

    public Socio? BuscarSocioPorCedula(string cedula)
    {
        for (int i = 0; i < totalSocios; i++)
        {
            if (socios[i].Cedula == cedula)
            {
                return socios[i];
            }
        }

        return null;
    }

    public void ListarAportes()
    {
        if (totalAportes == 0)
        {
            Console.WriteLine("No existen aportes registrados.");
            return;
        }

        Console.WriteLine("\n--- LISTADO DE APORTES ---");

        for (int i = 0; i < totalAportes; i++)
        {
            Aporte aporte = aportes[i];
            Socio? socio = BuscarSocioPorCedula(aporte.CedulaSocio);

            string nombreSocio = socio?.Nombre ?? "Socio no encontrado";

            Console.WriteLine($"ID: {aporte.Id}");
            Console.WriteLine($"Socio: {nombreSocio}");
            Console.WriteLine($"Cédula: {aporte.CedulaSocio}");
            Console.WriteLine($"Monto: ${aporte.Monto:F2}");
            Console.WriteLine($"Fecha: {aporte.Fecha:dd/MM/yyyy}");
            Console.WriteLine($"Concepto: {aporte.Concepto}");
            Console.WriteLine(new string('-', 35));
        }
    }

    public void BuscarAportesPorCedula(string cedula)
    {
        Socio? socio = BuscarSocioPorCedula(cedula);

        if (socio == null)
        {
            Console.WriteLine("No existe un socio registrado con esa cédula.");
            return;
        }

        bool encontrado = false;

        Console.WriteLine($"\n--- APORTES DE {socio.Nombre.ToUpper()} ---");

        for (int i = 0; i < totalAportes; i++)
        {
            if (aportes[i].CedulaSocio == cedula)
            {
                Aporte aporte = aportes[i];

                Console.WriteLine(
                    $"ID: {aporte.Id} | " +
                    $"Monto: ${aporte.Monto:F2} | " +
                    $"Fecha: {aporte.Fecha:dd/MM/yyyy} | " +
                    $"Concepto: {aporte.Concepto}");

                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("El socio existe, pero todavía no registra aportes.");
        }
    }
}

public class Program
{
    public static void Main()
    {
        RegistroAportes sistema = new RegistroAportes();
        bool continuar = true;

        while (continuar)
        {
            Console.WriteLine("\n=== REGISTRO DE APORTES DE ASOCIACIÓN ===");
            Console.WriteLine("1. Registrar socio");
            Console.WriteLine("2. Registrar aporte");
            Console.WriteLine("3. Listar aportes");
            Console.WriteLine("4. Buscar aportes por cédula");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarSocio(sistema);
                    break;

                case "2":
                    RegistrarAporte(sistema);
                    break;

                case "3":
                    sistema.ListarAportes();
                    break;

                case "4":
                    BuscarAportes(sistema);
                    break;

                case "5":
                    continuar = false;
                    Console.WriteLine("Programa finalizado.");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }

    private static void RegistrarSocio(RegistroAportes sistema)
    {
        Console.Write("Cédula: ");
        string cedula = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Nombre completo: ");
        string nombre = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Cargo: ");
        string cargo = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(cedula) ||
            string.IsNullOrWhiteSpace(nombre) ||
            string.IsNullOrWhiteSpace(cargo))
        {
            Console.WriteLine("Todos los datos del socio son obligatorios.");
            return;
        }

        bool registrado = sistema.RegistrarSocio(cedula, nombre, cargo);

        if (registrado)
        {
            Console.WriteLine("Socio registrado correctamente.");
        }
        else
        {
            Console.WriteLine(
                "No se pudo registrar el socio. " +
                "Verifique que la cédula no esté repetida.");
        }
    }

    private static void RegistrarAporte(RegistroAportes sistema)
    {
        Console.Write("Cédula del socio: ");
        string cedula = Console.ReadLine()?.Trim() ?? "";

        decimal monto = LeerMonto();
        DateTime fecha = LeerFecha();

        Console.Write("Concepto del aporte: ");
        string concepto = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(cedula) ||
            string.IsNullOrWhiteSpace(concepto))
        {
            Console.WriteLine("La cédula y el concepto son obligatorios.");
            return;
        }

        bool registrado = sistema.RegistrarAporte(
            cedula,
            monto,
            fecha,
            concepto);

        if (registrado)
        {
            Console.WriteLine("Aporte registrado correctamente.");
        }
        else
        {
            Console.WriteLine(
                "No se pudo registrar el aporte. " +
                "Verifique que el socio exista.");
        }
    }

    private static decimal LeerMonto()
    {
        while (true)
        {
            Console.Write("Monto del aporte: ");

            string entrada = (Console.ReadLine() ?? "")
                .Trim()
                .Replace(',', '.');

            if (decimal.TryParse(
                    entrada,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal monto) &&
                monto > 0)
            {
                return monto;
            }

            Console.WriteLine("Ingrese un monto numérico mayor que cero.");
        }
    }

    private static DateTime LeerFecha()
    {
        while (true)
        {
            Console.Write("Fecha del aporte (dd/MM/yyyy): ");
            string entrada = Console.ReadLine() ?? "";

            if (DateTime.TryParseExact(
                    entrada,
                    "dd/MM/yyyy",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fecha))
            {
                return fecha;
            }

            Console.WriteLine(
                "Ingrese la fecha usando el formato dd/MM/yyyy.");
        }
    }

    private static void BuscarAportes(RegistroAportes sistema)
    {
        Console.Write("Ingrese la cédula del socio: ");
        string cedula = Console.ReadLine()?.Trim() ?? "";

        sistema.BuscarAportesPorCedula(cedula);
    }
}