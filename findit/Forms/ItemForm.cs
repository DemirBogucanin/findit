using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Forma za unos i izmenu predmeta.
/// </summary>
public partial class ItemForm : Form
{
    private readonly ItemService _itemService = new();
    private Predmet? _postojeciPredmet;

    /// <summary>
    /// Predmet koji je uspešno sačuvan (koristi se za prikaz poklapanja).
    /// </summary>
    public Predmet? SacuvaniPredmet { get; private set; }

    public ItemForm()
    {
        InitializeComponent();
        dtpDatum.MaxDate = DateTime.Today;
    }

    /// <summary>
    /// Postavlja predmet koji se menja. Ako se ne pozove, forma je u režimu unosa.
    /// </summary>
    public void PostaviPredmet(Predmet predmet)
    {
        _postojeciPredmet = predmet;
    }

    private async void ItemForm_Load(object? sender, EventArgs e)
    {
        cmbTip.Items.AddRange(TipPredmeta.Svi);
        cmbStatus.Items.AddRange(StatusPredmeta.SviZaUnos);

        if (_postojeciPredmet?.Status == StatusPredmeta.Vracen)
        {
            cmbStatus.Items.Add(StatusPredmeta.Vracen);
        }

        cmbTip.SelectedItem = _postojeciPredmet?.Tip ?? TipPredmeta.Izgubljeno;
        cmbStatus.SelectedItem = _postojeciPredmet?.Status ?? StatusPredmeta.Aktivan;

        await UcitajSifrarnikeAsync();
    }

    private async Task UcitajSifrarnikeAsync()
    {
        try
        {
            List<Kategorija> kategorije = await _itemService.GetKategorijeAsync();
            cmbKategorija.DataSource = kategorije;
            cmbKategorija.DisplayMember = nameof(Kategorija.Naziv);
            cmbKategorija.ValueMember = nameof(Kategorija.KategorijaId);

            List<Lokacija> lokacije = await _itemService.GetLokacijeAsync();
            cmbLokacija.DataSource = lokacije;
            cmbLokacija.DisplayMember = nameof(Lokacija.Naziv);
            cmbLokacija.ValueMember = nameof(Lokacija.LokacijaId);

            PopuniPolja();
        }
        catch (Exception ex)
        {
            btnSacuvaj.Enabled = false;
            PrikaziPoruku("Greška pri učitavanju šifrarnika: " + ex.Message);
        }
    }

    private void PopuniPolja()
    {
        if (_postojeciPredmet is null)
        {
            Text = "FindIt - novi predmet";
            lblNaslov.Text = "Novi predmet";
            dtpDatum.Value = DateTime.Today;
            txtNaziv.Focus();
            return;
        }

        Text = "FindIt - izmena predmeta";
        lblNaslov.Text = "Izmena predmeta";

        txtNaziv.Text = _postojeciPredmet.Naziv;
        txtOpis.Text = _postojeciPredmet.Opis ?? string.Empty;
        txtKontakt.Text = _postojeciPredmet.Kontakt ?? string.Empty;
        cmbTip.SelectedItem = _postojeciPredmet.Tip;
        cmbStatus.SelectedItem = _postojeciPredmet.Status;

        DateTime datum = _postojeciPredmet.DatumDogadjaja.Date;
        dtpDatum.Value = datum <= DateTime.Today ? datum : DateTime.Today;

        cmbKategorija.SelectedValue = _postojeciPredmet.KategorijaId;
        cmbLokacija.SelectedValue = _postojeciPredmet.LokacijaId;

        txtNaziv.Focus();
        txtNaziv.SelectAll();
    }

    private async void btnSacuvaj_Click(object? sender, EventArgs e)
    {
        await SacuvajAsync();
    }

    private async Task SacuvajAsync()
    {
        PrikaziPoruku(string.Empty);

        if (!KorisnikSession.IsLoggedIn)
        {
            PrikaziPoruku("Niste prijavljeni.");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtNaziv.Text))
        {
            PrikaziPoruku("Naziv predmeta je obavezan.");
            txtNaziv.Focus();
            return;
        }

        if (cmbKategorija.SelectedValue is not int kategorijaId || kategorijaId <= 0)
        {
            PrikaziPoruku("Izaberite kategoriju.");
            cmbKategorija.Focus();
            return;
        }

        if (cmbLokacija.SelectedValue is not int lokacijaId || lokacijaId <= 0)
        {
            PrikaziPoruku("Izaberite lokaciju.");
            cmbLokacija.Focus();
            return;
        }

        if (dtpDatum.Value.Date > DateTime.Today)
        {
            PrikaziPoruku("Datum događaja ne može biti u budućnosti.");
            dtpDatum.Focus();
            return;
        }

        Predmet predmet = new()
        {
            PredmetId = _postojeciPredmet?.PredmetId ?? 0,
            KorisnikId = _postojeciPredmet?.KorisnikId ?? KorisnikSession.KorisnikId,
            KategorijaId = kategorijaId,
            LokacijaId = lokacijaId,
            Tip = cmbTip.SelectedItem?.ToString() ?? TipPredmeta.Izgubljeno,
            Naziv = txtNaziv.Text.Trim(),
            Opis = string.IsNullOrWhiteSpace(txtOpis.Text) ? null : txtOpis.Text.Trim(),
            DatumDogadjaja = dtpDatum.Value.Date,
            Status = cmbStatus.SelectedItem?.ToString() ?? StatusPredmeta.Aktivan,
            Kontakt = string.IsNullOrWhiteSpace(txtKontakt.Text) ? null : txtKontakt.Text.Trim()
        };

        PostaviZauzeto(true);
        bool uspesno = false;

        try
        {
            predmet.PredmetId = await _itemService.SacuvajAsync(
                predmet,
                KorisnikSession.KorisnikId,
                KorisnikSession.Uloga == UlogaKorisnika.Admin);

            SacuvaniPredmet = predmet;
            uspesno = true;
        }
        catch (ArgumentException ex)
        {
            PrikaziPoruku(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            PrikaziPoruku(ex.Message);
        }
        catch (Exception ex)
        {
            PrikaziPoruku("Greška pri čuvanju predmeta: " + ex.Message);
        }
        finally
        {
            if (!uspesno && !IsDisposed)
            {
                PostaviZauzeto(false);
            }
        }

        if (uspesno)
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
        cmbTip.Enabled = !zauzeto;
        txtNaziv.Enabled = !zauzeto;
        cmbKategorija.Enabled = !zauzeto;
        cmbLokacija.Enabled = !zauzeto;
        dtpDatum.Enabled = !zauzeto;
        cmbStatus.Enabled = !zauzeto;
        txtKontakt.Enabled = !zauzeto;
        txtOpis.Enabled = !zauzeto;
        Cursor = zauzeto ? Cursors.WaitCursor : Cursors.Default;
    }
}
