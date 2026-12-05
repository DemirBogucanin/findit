using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Forma za prijavu korisnika. Nakon uspješne prijave otvara <see cref="MainForm"/>.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthService _authService = new();

    public LoginForm()
    {
        InitializeComponent();
    }

    private async void btnPrijava_Click(object? sender, EventArgs e)
    {
        await PrijaviSeAsync();
    }

    private void btnRegistracija_Click(object? sender, EventArgs e)
    {
        using RegisterForm forma = new();

        if (forma.ShowDialog(this) == DialogResult.OK)
        {
            txtEmail.Text = forma.RegistrovaniEmail;
            txtLozinka.Clear();
            PrikaziPoruku("Registracija je uspješna. Možete se prijaviti.", false);
            txtLozinka.Focus();
        }
    }

    private async Task PrijaviSeAsync()
    {
        string email = txtEmail.Text.Trim();
        string lozinka = txtLozinka.Text;

        if (email.Length == 0 || lozinka.Length == 0)
        {
            PrikaziPoruku("Unesite email i lozinku.", true);
            return;
        }

        PostaviZauzeto(true);
        PrikaziPoruku(string.Empty, false);

        try
        {
            Korisnik? korisnik = await _authService.PrijaviAsync(email, lozinka);

            if (korisnik is null)
            {
                PrikaziPoruku("Pogrešan email ili lozinka.", true);
                txtLozinka.SelectAll();
                txtLozinka.Focus();
                return;
            }

            PopuniSesiju(korisnik);
            PostaviZauzeto(false);

            OtvoriGlavnuFormu();
        }
        catch (Exception ex)
        {
            PrikaziPoruku("Greška pri prijavi: " + ex.Message, true);
        }
        finally
        {
            if (!IsDisposed)
            {
                PostaviZauzeto(false);
            }
        }
    }

    /// <summary>
    /// Skriva formu za prijavu dok je otvorena glavna forma.
    /// Ako korisnik klikne „Odjava“, prikazuje se ponovo; inače se aplikacija zatvara.
    /// </summary>
    private void OtvoriGlavnuFormu()
    {
        Hide();

        using MainForm glavnaForma = new();
        glavnaForma.ShowDialog();

        if (glavnaForma.OdjavaZatrazena)
        {
            KorisnikSession.Logout();
            txtLozinka.Clear();
            PrikaziPoruku("Uspješno ste se odjavili.", false);
            Show();
            WindowState = FormWindowState.Normal;
            Activate();
            txtEmail.Focus();
        }
        else
        {
            Close();
        }
    }

    private static void PopuniSesiju(Korisnik korisnik)
    {
        KorisnikSession.KorisnikId = korisnik.KorisnikId;
        KorisnikSession.Ime = korisnik.Ime;
        KorisnikSession.Prezime = korisnik.Prezime;
        KorisnikSession.Email = korisnik.Email;
        KorisnikSession.Uloga = korisnik.Uloga;
    }

    private void PrikaziPoruku(string poruka, bool greska)
    {
        lblGreska.Text = poruka;
        lblGreska.ForeColor = greska ? Color.Firebrick : Color.SeaGreen;
    }

    private void PostaviZauzeto(bool zauzeto)
    {
        btnPrijava.Enabled = !zauzeto;
        btnRegistracija.Enabled = !zauzeto;
        txtEmail.Enabled = !zauzeto;
        txtLozinka.Enabled = !zauzeto;
        Cursor = zauzeto ? Cursors.WaitCursor : Cursors.Default;
    }
}
