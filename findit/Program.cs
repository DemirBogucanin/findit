using FindIt.DataAccess;
using FindIt.Forms;

namespace FindIt;

internal static class Program
{
    /// <summary>
    /// Ulazna tačka aplikacije.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        // Dijagnostički režim: provjera baze bez pokretanja forme.
        // Primjer: dotnet run --project findit -- --test-db
        if (args.Any(arg => string.Equals(arg, "--test-db", StringComparison.OrdinalIgnoreCase)))
        {
            TestDatabaseConnection();
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new ConnectionTestForm());
    }

    /// <summary>
    /// Otvara konekciju i vraća exit code 0 (uspjeh) ili 1 (greška).
    /// </summary>
    private static void TestDatabaseConnection()
    {
        try
        {
            DatabaseConnection.TestConnection();
            Console.WriteLine("Konekcija sa bazom findit_db je uspješna.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine("Greška pri konekciji sa bazom: " + ex.Message);
            Environment.ExitCode = 1;
        }
    }
}
