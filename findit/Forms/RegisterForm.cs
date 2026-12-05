using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Forma za registraciju novog korisnika (uloga se uvijek postavlja na „Korisnik“).
/// </summary>
public partial class RegisterForm : Form
{
    private readonly AuthService _authService = new();

    /// <summary>
    /// Email registrovanog korisnika (za popunjavanje forme za prijavu).
    /// </summary>
    public string RegistrovaniEmail { get; private set; } = string.Empty;

    public RegisterForm()
    {
        InitializeComponent();
    }

    private async void btnSacuvaj_Click(object? sender, EventArgs e)
    {
        PrikaziPoruku(string.Empty);
        PostaviZauzeto(true);

        bool uspjesno = false;

        try
        {
            Korisnik korisnik = await _authService.RegistrujAsync(
                txtIme.Text,
                txtPrezime.Text,
                txtEmail.Text,
                txtLozinka.Text,
                txtPotvrda.Text,
                txtTelefon.Text);

            RegistrovaniEmail = korisnik.Email;
            uspjesno = true;

            MessageBox.Show(
                this,
                "Registracija je uspješna. Sada se možete prijaviti.",
                "Registracija",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (ArgumentException ex)
        {
            PrikaziPoruku(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            PrikaziPoruku(ex.Message);
        }
        catch (Exception ex)
        {
            PrikaziPoruku("Greška pri registraciji: " + ex.Message);
        }
        finally
        {
            if (!uspjesno && !IsDisposed)
            {
                PostaviZauzeto(false);
            }
        }

        if (uspjesno)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void PrikaziPoruku(string poruka)
    {
        lblGreska.Text = poruka;
        lblGreska.ForeColor = Color.Firebrick;
    }

    private void PostaviZauzeto(bool zauzeto)
    {
        btnSacuvaj.Enabled = !zauzeto;
        btnOtkazi.Enabled = !zauzeto;
        txtIme.Enabled = !zauzeto;
        txtPrezime.Enabled = !zauzeto;
        txtEmail.Enabled = !zauzeto;
        txtTelefon.Enabled = !zauzeto;
        txtLozinka.Enabled = !zauzeto;
        txtPotvrda.Enabled = !zauzeto;
        Cursor = zauzeto ? Cursors.WaitCursor : Cursors.Default;
    }
}
