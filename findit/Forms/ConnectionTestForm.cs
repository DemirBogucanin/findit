using System.Drawing;
using FindIt.DataAccess;

namespace FindIt.Forms;

/// <summary>
/// Privremena forma za Korak 2: provjerava da li aplikacija može da se poveže na bazu.
/// U Koraku 3 biće zamijenjena formom za prijavu (loginFrm).
/// </summary>
public partial class ConnectionTestForm : Form
{
    public ConnectionTestForm()
    {
        InitializeComponent();

        try
        {
            lblServerValue.Text = DatabaseConnection.Server;
            lblBazaValue.Text = DatabaseConnection.Database;
        }
        catch (Exception)
        {
            lblServerValue.Text = "nije dostupno";
            lblBazaValue.Text = "nije dostupno";
        }
    }

    private async void ConnectionTestForm_Load(object? sender, EventArgs e)
    {
        await ProvjeriKonekcijuAsync();
    }

    private async void btnTest_Click(object? sender, EventArgs e)
    {
        await ProvjeriKonekcijuAsync();
    }

    /// <summary>
    /// Asinhrono testira konekciju i prikazuje rezultat bez blokiranja UI niti.
    /// </summary>
    private async Task ProvjeriKonekcijuAsync()
    {
        btnTest.Enabled = false;
        lblStatus.Text = "Provjeravam konekciju...";
        lblStatus.ForeColor = Color.DimGray;

        try
        {
            await DatabaseConnection.TestConnectionAsync();
            lblStatus.Text = "Konekcija sa bazom je uspješna.";
            lblStatus.ForeColor = Color.SeaGreen;
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Konekcija nije uspjela.";
            lblStatus.ForeColor = Color.Firebrick;

            MessageBox.Show(
                this,
                "Neuspješno povezivanje sa bazom:\n\n" + ex.Message,
                "Greška konekcije",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnTest.Enabled = true;
        }
    }
}
