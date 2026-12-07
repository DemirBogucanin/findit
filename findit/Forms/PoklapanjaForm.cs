using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Prikaz predloženih poklapanja za jedan predmet, sa potvrdom ili odbijanjem.
/// </summary>
public partial class PoklapanjaForm : Form
{
    private readonly MatchingService _matchingService = new();
    private readonly Predmet _predmet;

    public PoklapanjaForm(Predmet predmet)
    {
        _predmet = predmet;
        InitializeComponent();
        KonfigurisiGrid();
    }

    private bool JeAdmin => KorisnikSession.Uloga == UlogaKorisnika.Admin;

    private async void PoklapanjaForm_Load(object? sender, EventArgs e)
    {
        Text = $"FindIt - poklapanja (predmet #{_predmet.PredmetId})";
        lblInfo.Text = $"{_predmet.Tip}: {_predmet.Naziv}";
        await UcitajAsync();
    }

    private void KonfigurisiGrid()
    {
        dgvPoklapanja.AutoGenerateColumns = false;
        dgvPoklapanja.EnableHeadersVisualStyles = false;
        dgvPoklapanja.Columns.Clear();

        dgvPoklapanja.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 58, 95);
        dgvPoklapanja.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvPoklapanja.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        dgvPoklapanja.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
        dgvPoklapanja.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 222, 240);
        dgvPoklapanja.DefaultCellStyle.SelectionForeColor = Color.Black;
        dgvPoklapanja.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        DodajKolonu(nameof(Poklapanje.PoklapanjeId), "ID", 5, null, DataGridViewContentAlignment.MiddleCenter);
        DodajKolonu(nameof(Poklapanje.ProcenatSlicnosti), "Sličnost (%)", 12, "0.00", DataGridViewContentAlignment.MiddleCenter);
        DodajKolonu(nameof(Poklapanje.Status), "Status", 14);
        DodajKolonu(nameof(Poklapanje.IzgubljeniNaziv), "Izgubljeni predmet", 28);
        DodajKolonu(nameof(Poklapanje.PronadjeniNaziv), "Pronađeni predmet", 28);
        DodajKolonu(nameof(Poklapanje.DatumKreiranja), "Datum", 13, "dd.MM.yyyy");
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

        dgvPoklapanja.Columns.Add(kolona);
    }

    private async Task UcitajAsync()
    {
        try
        {
            List<Poklapanje> poklapanja = await _matchingService.GetZaPredmetAsync(_predmet.PredmetId);

            dgvPoklapanja.DataSource = null;
            dgvPoklapanja.DataSource = poklapanja;

            lblPoruka.Text = poklapanja.Count == 0
                ? "Nema poklapanja za ovaj predmet."
                : "Izaberite predlog i potvrdite ga ako opisuje isti predmet.";

            AzurirajDugmice();
        }
        catch (Exception ex)
        {
            lblPoruka.Text = "Greška pri učitavanju poklapanja: " + ex.Message;
            btnPotvrdi.Enabled = false;
            btnOdbij.Enabled = false;
        }
    }

    private Poklapanje? DajSelektovano()
    {
        return dgvPoklapanja.CurrentRow?.DataBoundItem as Poklapanje;
    }

    private bool MozeMenjati(Poklapanje poklapanje)
    {
        return JeAdmin ||
               poklapanje.IzgubljeniKorisnikId == KorisnikSession.KorisnikId ||
               poklapanje.PronadjeniKorisnikId == KorisnikSession.KorisnikId;
    }

    private void AzurirajDugmice()
    {
        Poklapanje? poklapanje = DajSelektovano();

        bool predlog = poklapanje is not null &&
                       poklapanje.Status == StatusPoklapanja.Predlozeno &&
                       MozeMenjati(poklapanje);

        btnPotvrdi.Enabled = predlog;
        btnOdbij.Enabled = predlog;
    }

    private async void btnPotvrdi_Click(object? sender, EventArgs e)
    {
        Poklapanje? poklapanje = DajSelektovano();

        if (poklapanje is null)
        {
            return;
        }

        try
        {
            await _matchingService.PotvrdiAsync(
                poklapanje.PoklapanjeId,
                KorisnikSession.KorisnikId,
                JeAdmin);

            lblPoruka.Text = "Poklapanje je potvrđeno. Oba predmeta su označena kao pronađena.";
            await UcitajAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, ex.Message, "Nedozvoljena akcija",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri potvrdi poklapanja:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnOdbij_Click(object? sender, EventArgs e)
    {
        Poklapanje? poklapanje = DajSelektovano();

        if (poklapanje is null)
        {
            return;
        }

        try
        {
            await _matchingService.OdbijAsync(
                poklapanje.PoklapanjeId,
                KorisnikSession.KorisnikId,
                JeAdmin);

            lblPoruka.Text = "Predlog poklapanja je odbijen.";
            await UcitajAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            MessageBox.Show(this, ex.Message, "Nedozvoljena akcija",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri odbijanju poklapanja:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvPoklapanja_SelectionChanged(object? sender, EventArgs e)
    {
        AzurirajDugmice();
    }
}
