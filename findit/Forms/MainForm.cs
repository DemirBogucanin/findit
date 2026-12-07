using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Glavna forma: prikaz, pretraga i CRUD operacije nad predmetima.
/// Korisnik menja samo svoje predmete, Admin može sve.
/// </summary>
public partial class MainForm : Form
{
    private readonly ItemService _itemService = new();
    private readonly MatchingService _matchingService = new();
    private readonly System.Windows.Forms.Timer _pretragaTimer = new() { Interval = 350 };

    private CancellationTokenSource? _pretragaCts;
    private bool _popunjavanjeFiltera = true;

    /// <summary>
    /// Postavlja se na <c>true</c> kada korisnik klikne „Odjavi se“.
    /// </summary>
    public bool OdjavaZatrazena { get; private set; }

    private bool JeAdmin => KorisnikSession.Uloga == UlogaKorisnika.Admin;

    public MainForm()
    {
        InitializeComponent();
        KonfigurisiGrid();
        _pretragaTimer.Tick += PretragaTimer_Tick;
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        if (!KorisnikSession.IsLoggedIn)
        {
            MessageBox.Show(this, "Niste prijavljeni.", "Greška",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        lblKorisnik.Text = $"Prijavljen: {KorisnikSession.PunoIme} ({KorisnikSession.Uloga})";
        Text = $"FindIt - {KorisnikSession.PunoIme}";

        await UcitajFiltereAsync();
        _popunjavanjeFiltera = false;
        await UcitajPredmeteAsync();
    }

    private void KonfigurisiGrid()
    {
        dgvPredmeti.AutoGenerateColumns = false;
        dgvPredmeti.EnableHeadersVisualStyles = false;
        dgvPredmeti.Columns.Clear();

        dgvPredmeti.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 58, 95);
        dgvPredmeti.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvPredmeti.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvPredmeti.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dgvPredmeti.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
        dgvPredmeti.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 222, 240);
        dgvPredmeti.DefaultCellStyle.SelectionForeColor = Color.Black;
        dgvPredmeti.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        DodajKolonu(nameof(Predmet.PredmetId), "ID", 4, null, DataGridViewContentAlignment.MiddleCenter);
        DodajKolonu(nameof(Predmet.Tip), "Tip", 9);
        DodajKolonu(nameof(Predmet.Naziv), "Naziv", 22);
        DodajKolonu(nameof(Predmet.KategorijaNaziv), "Kategorija", 12);
        DodajKolonu(nameof(Predmet.LokacijaNaziv), "Lokacija", 13);
        DodajKolonu(nameof(Predmet.DatumDogadjaja), "Datum", 10, "dd.MM.yyyy");
        DodajKolonu(nameof(Predmet.Status), "Status", 9);
        DodajKolonu(nameof(Predmet.KorisnikPunoIme), "Prijavio", 13);
        DodajKolonu(nameof(Predmet.Kontakt), "Kontakt", 14);
    }

    private void DodajKolonu(
        string svojstvo,
        string naslov,
        float tezina,
        string? format = null,
        DataGridViewContentAlignment poravnanje = DataGridViewContentAlignment.MiddleLeft)
    {
        DataGridViewTextBoxColumn kolona = new()
        {
            DataPropertyName = svojstvo,
            HeaderText = naslov,
            FillWeight = tezina,
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = poravnanje }
        };

        if (format is not null)
        {
            kolona.DefaultCellStyle.Format = format;
        }

        dgvPredmeti.Columns.Add(kolona);
    }

    /// <summary>
    /// Punjenje filtera šifrarnicima. Tokom punjenja se ne pokreće pretraga.
    /// </summary>
    private async Task UcitajFiltereAsync()
    {
        try
        {
            List<Kategorija> kategorije = new()
            {
                new Kategorija { KategorijaId = 0, Naziv = "Sve kategorije" }
            };
            kategorije.AddRange(await _itemService.GetKategorijeAsync());

            cmbKategorijaFilter.DataSource = kategorije;
            cmbKategorijaFilter.DisplayMember = nameof(Kategorija.Naziv);
            cmbKategorijaFilter.ValueMember = nameof(Kategorija.KategorijaId);
            cmbKategorijaFilter.SelectedIndex = 0;

            List<Lokacija> lokacije = new()
            {
                new Lokacija { LokacijaId = 0, Naziv = "Sve lokacije" }
            };
            lokacije.AddRange(await _itemService.GetLokacijeAsync());

            cmbLokacijaFilter.DataSource = lokacije;
            cmbLokacijaFilter.DisplayMember = nameof(Lokacija.Naziv);
            cmbLokacijaFilter.ValueMember = nameof(Lokacija.LokacijaId);
            cmbLokacijaFilter.SelectedIndex = 0;

            cmbTipFilter.Items.Add("Svi");
            cmbTipFilter.Items.AddRange(TipPredmeta.Svi);
            cmbTipFilter.SelectedIndex = 0;

            cmbStatusFilter.Items.Add("Svi");
            cmbStatusFilter.Items.AddRange(StatusPredmeta.Svi);
            cmbStatusFilter.SelectedIndex = 0;

            dtpOd.Value = DateTime.Today.AddMonths(-1);
            dtpOd.Checked = false;
            dtpDo.Value = DateTime.Today;
            dtpDo.Checked = false;
        }
        catch (Exception ex)
        {
            PostaviPoruku("Greška pri učitavanju filtera.", true);
            MessageBox.Show(this, "Neuspešno učitavanje filtera iz baze:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private PretragaFilter SastaviFilter()
    {
        int? kategorijaId = cmbKategorijaFilter.SelectedValue is int k && k > 0 ? k : null;
        int? lokacijaId = cmbLokacijaFilter.SelectedValue is int l && l > 0 ? l : null;

        return new PretragaFilter
        {
            Tekst = txtPretraga.Text,
            KategorijaId = kategorijaId,
            LokacijaId = lokacijaId,
            Tip = cmbTipFilter.SelectedIndex > 0 ? cmbTipFilter.SelectedItem?.ToString() : null,
            Status = cmbStatusFilter.SelectedIndex > 0 ? cmbStatusFilter.SelectedItem?.ToString() : null,
            DatumOd = dtpOd.Checked ? dtpOd.Value.Date : null,
            DatumDo = dtpDo.Checked ? dtpDo.Value.Date : null,
            KorisnikId = chkSamoMoji.Checked ? KorisnikSession.KorisnikId : null
        };
    }

    /// <summary>
    /// Učitava predmete prema trenutnom filteru i puni DataGridView.
    /// Prethodni zahtev se otkazuje ako je korisnik brzo promenio filter.
    /// </summary>
    private async Task UcitajPredmeteAsync()
    {
        _pretragaCts?.Cancel();
        CancellationTokenSource cts = new();
        _pretragaCts = cts;

        PostaviPoruku("Učitavanje predmeta...", false);

        try
        {
            List<Predmet> predmeti = await _itemService.PretraziAsync(SastaviFilter(), cts.Token);

            if (cts.IsCancellationRequested)
            {
                return;
            }

            dgvPredmeti.DataSource = null;
            dgvPredmeti.DataSource = predmeti;
            lblUkupno.Text = $"Pronađeno predmeta: {predmeti.Count}";
            PostaviPoruku(string.Empty, false);
        }
        catch (OperationCanceledException)
        {
            // Noviji zahtev je preuzeo pretragu.
        }
        catch (Exception ex)
        {
            PostaviPoruku("Greška pri učitavanju.", true);
            MessageBox.Show(this, "Neuspešno učitavanje predmeta iz baze:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (_pretragaCts == cts)
            {
                _pretragaCts = null;
                AzurirajDugmice();
            }

            cts.Dispose();
        }
    }

    private Predmet? DajSelektovaniPredmet()
    {
        return dgvPredmeti.CurrentRow?.DataBoundItem as Predmet;
    }

    private bool MozeMenjati(Predmet predmet)
    {
        return JeAdmin || predmet.KorisnikId == KorisnikSession.KorisnikId;
    }

    private void AzurirajDugmice()
    {
        Predmet? predmet = DajSelektovaniPredmet();
        bool dozvoljeno = predmet is not null && MozeMenjati(predmet);

        btnIzmeni.Enabled = dozvoljeno;
        btnObrisi.Enabled = dozvoljeno;
        btnPoklapanja.Enabled = predmet is not null;
        btnVraceno.Enabled = dozvoljeno && predmet?.Status == StatusPredmeta.Pronadjen;
    }

    private async void btnNovi_Click(object? sender, EventArgs e)
    {
        using ItemForm forma = new();

        if (forma.ShowDialog(this) == DialogResult.OK)
        {
            await UcitajPredmeteAsync();

            if (forma.SacuvaniPredmet is not null)
            {
                await PrikaziPoklapanjaAsync(forma.SacuvaniPredmet, automatski: true);
            }
        }
    }

    private async void btnIzmeni_Click(object? sender, EventArgs e)
    {
        await OtvoriIzmenuAsync();
    }

    private async Task OtvoriIzmenuAsync()
    {
        Predmet? predmet = DajSelektovaniPredmet();

        if (predmet is null)
        {
            return;
        }

        if (!MozeMenjati(predmet))
        {
            MessageBox.Show(this, "Možete menjati samo svoje predmete.",
                "Nedozvoljena akcija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using ItemForm forma = new();
        forma.PostaviPredmet(predmet);

        if (forma.ShowDialog(this) == DialogResult.OK)
        {
            await UcitajPredmeteAsync();

            if (forma.SacuvaniPredmet is not null)
            {
                await PrikaziPoklapanjaAsync(forma.SacuvaniPredmet, automatski: true);
            }
        }
    }

    private async Task PrikaziPoklapanjaAsync(Predmet predmet, bool automatski)
    {
        try
        {
            List<Poklapanje> poklapanja = await _matchingService.PronadjiIPredloziAsync(predmet.PredmetId);
            int predloga = poklapanja.Count(p => p.Status == StatusPoklapanja.Predlozeno);

            if (automatski && predloga == 0)
            {
                PostaviPoruku("Nema novih predloga poklapanja.", false);
                return;
            }

            using PoklapanjaForm forma = new(predmet);
            forma.ShowDialog(this);
            await UcitajPredmeteAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri uparivanju predmeta:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnPoklapanja_Click(object? sender, EventArgs e)
    {
        Predmet? predmet = DajSelektovaniPredmet();

        if (predmet is null)
        {
            return;
        }

        await PrikaziPoklapanjaAsync(predmet, automatski: false);
    }

    private async void btnVraceno_Click(object? sender, EventArgs e)
    {
        Predmet? predmet = DajSelektovaniPredmet();

        if (predmet is null)
        {
            return;
        }

        if (!MozeMenjati(predmet))
        {
            MessageBox.Show(this, "Možete menjati samo svoje predmete.",
                "Nedozvoljena akcija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (predmet.Status != StatusPredmeta.Pronadjen)
        {
            MessageBox.Show(this,
                "Predmet mora biti pronađen pre nego što ga označite kao vraćen.",
                "Status „Vraćen“", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult potvrda = MessageBox.Show(
            this,
            $"Označiti predmet „{predmet.Naziv}“ kao vraćen?\n\n" +
            "Ako postoji potvrđeno poklapanje, i povezani predmet će biti označen kao vraćen.",
            "Potvrda statusa „Vraćen“",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (potvrda != DialogResult.Yes)
        {
            return;
        }

        try
        {
            int broj = await _itemService.OznaciVracenoAsync(
                predmet.PredmetId,
                KorisnikSession.KorisnikId,
                JeAdmin);

            PostaviPoruku($"Broj predmeta označenih kao vraćeni: {broj}.", false);
            await UcitajPredmeteAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, ex.Message, "Nedozvoljena akcija",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, ex.Message, "Status „Vraćen“",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri promeni statusa:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnStatistika_Click(object? sender, EventArgs e)
    {
        using StatisticsForm forma = new();
        forma.ShowDialog(this);
    }

    private async void btnObrisi_Click(object? sender, EventArgs e)
    {
        Predmet? predmet = DajSelektovaniPredmet();

        if (predmet is null)
        {
            return;
        }

        if (!MozeMenjati(predmet))
        {
            MessageBox.Show(this, "Možete brisati samo svoje predmete.",
                "Nedozvoljena akcija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult potvrda = MessageBox.Show(
            this,
            $"Da li sigurno želite obrisati predmet „{predmet.Naziv}“?",
            "Potvrda brisanja",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        if (potvrda != DialogResult.Yes)
        {
            return;
        }

        try
        {
            await _itemService.ObrisiAsync(
                predmet.PredmetId,
                KorisnikSession.KorisnikId,
                JeAdmin);

            await UcitajPredmeteAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, ex.Message, "Nedozvoljena akcija",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri brisanju predmeta:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnOsvezi_Click(object? sender, EventArgs e)
    {
        await UcitajPredmeteAsync();
    }

    private void btnResetFilter_Click(object? sender, EventArgs e)
    {
        _popunjavanjeFiltera = true;

        txtPretraga.Clear();
        cmbKategorijaFilter.SelectedIndex = 0;
        cmbLokacijaFilter.SelectedIndex = 0;
        cmbTipFilter.SelectedIndex = 0;
        cmbStatusFilter.SelectedIndex = 0;
        dtpOd.Checked = false;
        dtpDo.Checked = false;
        chkSamoMoji.Checked = false;

        _popunjavanjeFiltera = false;
        _ = UcitajPredmeteAsync();
    }

    private void txtPretraga_TextChanged(object? sender, EventArgs e)
    {
        if (_popunjavanjeFiltera)
        {
            return;
        }

        _pretragaTimer.Stop();
        _pretragaTimer.Start();
    }

    private async void PretragaTimer_Tick(object? sender, EventArgs e)
    {
        _pretragaTimer.Stop();
        await UcitajPredmeteAsync();
    }

    private async void Filter_Changed(object? sender, EventArgs e)
    {
        if (_popunjavanjeFiltera)
        {
            return;
        }

        await UcitajPredmeteAsync();
    }

    private void btnOdjava_Click(object? sender, EventArgs e)
    {
        DialogResult potvrda = MessageBox.Show(
            this,
            "Da li se želite odjaviti?",
            "Odjava",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (potvrda != DialogResult.Yes)
        {
            return;
        }

        OdjavaZatrazena = true;
        Close();
    }

    private async void dgvPredmeti_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
        {
            return;
        }

        await OtvoriIzmenuAsync();
    }

    private void dgvPredmeti_SelectionChanged(object? sender, EventArgs e)
    {
        AzurirajDugmice();
    }

    private void dgvPredmeti_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.CellStyle is null)
        {
            return;
        }

        string svojstvo = dgvPredmeti.Columns[e.ColumnIndex].DataPropertyName;
        string vrednost = e.Value?.ToString() ?? string.Empty;

        if (svojstvo == nameof(Predmet.Status))
        {
            e.CellStyle.ForeColor = vrednost switch
            {
                StatusPredmeta.Vracen => Color.SlateGray,
                StatusPredmeta.Pronadjen => Color.SeaGreen,
                _ => Color.FromArgb(31, 58, 95)
            };
        }
        else if (svojstvo == nameof(Predmet.Tip))
        {
            e.CellStyle.ForeColor = vrednost == TipPredmeta.Izgubljeno
                ? Color.Firebrick
                : Color.SeaGreen;
        }
    }

    private void PostaviPoruku(string poruka, bool greska)
    {
        lblPoruka.Text = poruka;
        lblPoruka.ForeColor = greska ? Color.Firebrick : Color.DimGray;
    }
}
