using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Glavna forma: prikaz svih predmeta i CRUD operacije.
/// Korisnik mijenja samo svoje predmete, Admin može sve.
/// </summary>
public partial class MainForm : Form
{
    private readonly ItemService _itemService = new();

    /// <summary>
    /// Postavlja se na <c>true</c> kada korisnik klikne „Odjavi se“.
    /// </summary>
    public bool OdjavaZatrazena { get; private set; }

    private bool JeAdmin => KorisnikSession.Uloga == UlogaKorisnika.Admin;

    public MainForm()
    {
        InitializeComponent();
        KonfigurisiGrid();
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
    /// Učitava sve predmete iz baze i puni DataGridView.
    /// </summary>
    private async Task UcitajPredmeteAsync()
    {
        PostaviPoruku("Učitavanje predmeta...", false);
        btnOsvjezi.Enabled = false;

        try
        {
            List<Predmet> predmeti = await _itemService.GetAllAsync();

            dgvPredmeti.DataSource = null;
            dgvPredmeti.DataSource = predmeti;
            lblUkupno.Text = $"Ukupno predmeta: {predmeti.Count}";
            PostaviPoruku(string.Empty, false);
        }
        catch (Exception ex)
        {
            PostaviPoruku("Greška pri učitavanju.", true);
            MessageBox.Show(this, "Neuspješno učitavanje predmeta iz baze:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnOsvjezi.Enabled = true;
            AzurirajDugmice();
        }
    }

    private Predmet? DajSelektovaniPredmet()
    {
        return dgvPredmeti.CurrentRow?.DataBoundItem as Predmet;
    }

    private bool SmijeMijenjati(Predmet predmet)
    {
        return JeAdmin || predmet.KorisnikId == KorisnikSession.KorisnikId;
    }

    private void AzurirajDugmice()
    {
        Predmet? predmet = DajSelektovaniPredmet();
        bool dozvoljeno = predmet is not null && SmijeMijenjati(predmet);

        btnIzmeni.Enabled = dozvoljeno;
        btnObrisi.Enabled = dozvoljeno;
    }

    private async void btnNovi_Click(object? sender, EventArgs e)
    {
        using ItemForm forma = new();

        if (forma.ShowDialog(this) == DialogResult.OK)
        {
            await UcitajPredmeteAsync();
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

        if (!SmijeMijenjati(predmet))
        {
            MessageBox.Show(this, "Možete mijenjati samo svoje predmete.",
                "Nedozvoljena akcija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using ItemForm forma = new();
        forma.PostaviPredmet(predmet);

        if (forma.ShowDialog(this) == DialogResult.OK)
        {
            await UcitajPredmeteAsync();
        }
    }

    private async void btnObrisi_Click(object? sender, EventArgs e)
    {
        Predmet? predmet = DajSelektovaniPredmet();

        if (predmet is null)
        {
            return;
        }

        if (!SmijeMijenjati(predmet))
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

    private async void btnOsvjezi_Click(object? sender, EventArgs e)
    {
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
        string vrijednost = e.Value?.ToString() ?? string.Empty;

        if (svojstvo == nameof(Predmet.Status))
        {
            e.CellStyle.ForeColor = vrijednost switch
            {
                StatusPredmeta.Vracen => Color.SlateGray,
                StatusPredmeta.Pronadjen => Color.SeaGreen,
                _ => Color.FromArgb(31, 58, 95)
            };
        }
        else if (svojstvo == nameof(Predmet.Tip))
        {
            e.CellStyle.ForeColor = vrijednost == TipPredmeta.Izgubljeno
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
