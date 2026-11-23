using System.Configuration;
using MySql.Data.MySqlClient;

namespace findit
{
    /// <summary>
    /// Pomoćna klasa za pristup MySQL bazi podataka.
    /// </summary>
    public static class DatabaseHelper
    {
        // Koristi isti connection string kao konekcija "findit_db" iz App.config.
        private const string FallbackConnectionString =
            "Server=localhost;Port=3306;Database=findit_db;Uid=root;Pwd=;Character Set=utf8mb4;";

        private static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings =
                    ConfigurationManager.ConnectionStrings["findit_db"];

                return settings != null ? settings.ConnectionString : FallbackConnectionString;
            }
        }

        /// <summary>
        /// Vraća novu (zatvorenu) konekciju ka bazi.
        /// Pozivalac je odgovoran da je otvori i zatvori.
        /// </summary>
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
