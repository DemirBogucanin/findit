using System;
using System.Configuration;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace findit
{
    public static class Konekcija
    {
        private static string konekcioniString = ConfigurationManager.ConnectionStrings["findit_db"]?.ConnectionString 
            ?? "Server=localhost;Database=findit_db;Uid=root;Pwd=;";

        public static MySqlConnection PoveziSe()
        {
            try
            {
                return new MySqlConnection(konekcioniString);
            }
            catch (Exception ex)
            {
                throw new Exception("Greška pri kreiranju konekcije: " + ex.Message);
            }
        }

        public static bool TestKonekcije()
        {
            try
            {
                using (MySqlConnection konekcija = PoveziSe())
                {
                    konekcija.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Neuspešno povezivanje sa bazom: " + ex.Message, 
                                "Greška Konekcije", 
                                MessageBoxButtons.OK, 
                                MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
