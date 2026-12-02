using System.Text.Json;
using MySql.Data.MySqlClient;

namespace FindIt.DataAccess;

/// <summary>
/// Centralno mjesto za kreiranje i testiranje MySQL konekcija.
/// Connection string se čita iz <c>appsettings.json</c> (sekcija ConnectionStrings),
/// a ako fajl ne postoji koristi se lokalna XAMPP konfiguracija.
/// </summary>
public static class DatabaseConnection
{
    private const string ConnectionStringName = "findit_db";

    /// <summary>
    /// Rezervna vrijednost za lokalni XAMPP (MySQL root bez lozinke).
    /// Koristi se samo ako appsettings.json nije pronađen.
    /// </summary>
    private const string DefaultConnectionString =
        "Server=localhost;Port=3306;Database=findit_db;Uid=root;Pwd=;Character Set=utf8mb4;";

    private static readonly Lazy<string> LazyConnectionString = new(LoadConnectionString);

    /// <summary>
    /// Aktuelni connection string (bez ponovnog čitanja fajla).
    /// </summary>
    public static string ConnectionString => LazyConnectionString.Value;

    /// <summary>
    /// Naziv servera iz connection stringa (npr. <c>localhost</c>).
    /// </summary>
    public static string Server => new MySqlConnectionStringBuilder(ConnectionString).Server;

    /// <summary>
    /// Naziv baze iz connection stringa (npr. <c>findit_db</c>).
    /// </summary>
    public static string Database => new MySqlConnectionStringBuilder(ConnectionString).Database;

    /// <summary>
    /// Kreira novu, zatvorenu konekciju. Pozivalac je odgovoran da je otvori i zatvori.
    /// </summary>
    public static MySqlConnection CreateConnection()
    {
        return new MySqlConnection(ConnectionString);
    }

    /// <summary>
    /// Otvara konekciju i vraća je pozivaocu (koristi se uz <c>using</c>).
    /// </summary>
    public static MySqlConnection OpenConnection()
    {
        MySqlConnection connection = CreateConnection();
        connection.Open();
        return connection;
    }

    /// <summary>
    /// Sinhrona provjera konekcije. Baca izuzetak ako veza nije uspostavljena.
    /// </summary>
    public static void TestConnection()
    {
        using MySqlConnection connection = CreateConnection();
        connection.Open();
    }

    /// <summary>
    /// Asinhrona provjera konekcije (ne blokira UI nit).
    /// Baca izuzetak ako veza nije uspostavljena.
    /// </summary>
    public static async Task TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        using MySqlConnection connection = CreateConnection();
        await connection.OpenAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Učitava connection string iz appsettings.json ili vraća rezervnu vrijednost.
    /// </summary>
    private static string LoadConnectionString()
    {
        string configPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(configPath))
        {
            return DefaultConnectionString;
        }

        try
        {
            using FileStream stream = File.OpenRead(configPath);
            using JsonDocument document = JsonDocument.Parse(stream);

            if (document.RootElement.TryGetProperty("ConnectionStrings", out JsonElement section) &&
                section.TryGetProperty(ConnectionStringName, out JsonElement value))
            {
                string? connectionString = value.GetString();

                if (!string.IsNullOrWhiteSpace(connectionString))
                {
                    return connectionString;
                }
            }
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                "appsettings.json nije ispravan JSON. Provjerite format konfiguracije.", ex);
        }

        return DefaultConnectionString;
    }
}
