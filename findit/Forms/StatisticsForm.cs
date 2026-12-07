using System.Drawing;
using FindIt.Models;
using FindIt.Services;

namespace FindIt.Forms;

/// <summary>
/// Prikaz statistike i izvoz izveštaja u CSV.
/// </summary>
public partial class StatisticsForm : Form
{
    private readonly StatisticsService _statisticsService = new();

    public StatisticsForm()
    {
        InitializeComponent();
        KonfigurisiGridove();
    }

    private async void StatisticsForm_Load(object? sender, EventArgs e)
    {
        await UcitajAsync();
    }

    private void KonfigurisiGridove()
    {
        KonfigurisiGrid(
            dgvKategorije,
            ("Naziv", "Kategorija", 34f, null, DataGridViewContentAlignment.MiddleLeft),
            ("Ukupno", "Ukupno", 14f, null, DataGridViewContentAlignment.MiddleCenter),
            ("Izgubljeno", "Izgubljeno", 14f, null, DataGridViewContentAlignment.MiddleCenter),
            ("Nadjeno", "Nađeno", 14f, null, DataGridViewContentAlignment.MiddleCenter),
            ("Vraceno", "Vraćeno", 14f, null, DataGridViewContentAlignment.MiddleCenter));

        KonfigurisiGrid(
            dgvLokacije,
            ("Naziv", "Lokacija", 50f, null, DataGridViewContentAlignment.MiddleLeft),
            ("Ukupno", "Ukupno", 20f, null, DataGridViewContentAlignment.MiddleCenter),
            ("Vraceno", "Vraćeno", 20f, null, DataGridViewContentAlignment.MiddleCenter));

        KonfigurisiGrid(
            dgvMeseci,
            ("Mesec", "Mesec", 40f, null, DataGridViewContentAlignment.MiddleLeft),
            ("Ukupno", "Ukupno", 20f, null, DataGridViewContentAlignment.MiddleCenter),
            ("Vraceno", "Vraćeno", 20f, null, DataGridViewContentAlignment.MiddleCenter));
    }

    private static void KonfigurisiGrid(
        DataGridView grid,
        params (string Svojstvo, string Naslov, float Tezina, string? Format, DataGridViewContentAlignment Poravnanje)[] kolone)
    {
        grid.AutoGenerateColumns = false;
        grid.EnableHeadersVisualStyles = false;
        grid.Columns.Clear();

        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(31, 58, 95);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 251);
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(210, 222, 240);
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        foreach ((string svojstvo, string naslov, float tezina, string? format, DataGridViewContentAlignment poravnanje) in kolone)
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

            grid.Columns.Add(kolona);
        }
    }

    private async Task UcitajAsync()
    {
        btnOsvezi.Enabled = false;
        lblPoruka.Text = "Učitavanje statistike...";

        try
        {
            StatistikaSa sa = await _statisticsService.GetSaAsync();
            List<StatistikaPoKategoriji> kategorije = await _statisticsService.GetPoKategorijamaAsync();
            List<StatistikaPoLokaciji> lokacije = await _statisticsService.GetPoLokacijamaAsync();
            List<StatistikaPoMesecu> meseci = await _statisticsService.GetPoMesecimaAsync();

            lblUkupnoPredmetaValue.Text = sa.UkupnoPredmeta.ToString();
            lblIzgubljenoValue.Text = sa.Izgubljeno.ToString();
            lblNadjenoValue.Text = sa.Nadjeno.ToString();
            lblAktivnoValue.Text = sa.Aktivno.ToString();
            lblPronadjenoValue.Text = sa.Pronadjeno.ToString();
            lblVracenoValue.Text = sa.Vraceno.ToString();
            lblKorisnikaValue.Text = sa.UkupnoKorisnika.ToString();
            lblPoklapanjaValue.Text = sa.UkupnoPoklapanja.ToString();
            lblPotvrdjenoValue.Text = sa.PotvrdjenoPoklapanja.ToString();
            lblUspehValue.Text = sa.ProcenatUspeha.ToString("0.00");
            lblPoklapanjaProcenatValue.Text = sa.ProcenatPoklapanja.ToString("0.00");

            dgvKategorije.DataSource = null;
            dgvKategorije.DataSource = kategorije;

            dgvLokacije.DataSource = null;
            dgvLokacije.DataSource = lokacije;

            dgvMeseci.DataSource = null;
            dgvMeseci.DataSource = meseci;

            lblPoruka.Text = "Podaci su osveženi: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");
        }
        catch (Exception ex)
        {
            lblPoruka.Text = "Greška pri učitavanju statistike.";
            MessageBox.Show(this, "Neuspešno učitavanje statistike:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnOsvezi.Enabled = true;
        }
    }

    private async void btnOsvezi_Click(object? sender, EventArgs e)
    {
        await UcitajAsync();
    }

    private async void btnIzveziCsv_Click(object? sender, EventArgs e)
    {
        using SaveFileDialog dialog = new()
        {
            Title = "Izvezi statistiku u CSV",
            Filter = "CSV fajl (*.csv)|*.csv",
            FileName = $"findit-statistika-{DateTime.Now:yyyyMMdd}.csv",
            DefaultExt = "csv",
            AddExtension = true
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            await _statisticsService.IzveziCsvAsync(dialog.FileName);

            lblPoruka.Text = "Izvezeno u: " + dialog.FileName;
            MessageBox.Show(this, "Statistika je uspešno izvezena u CSV fajl.",
                "Izvoz", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, "Greška pri izvozu u CSV:\n\n" + ex.Message,
                "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
