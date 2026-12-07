#nullable disable

namespace FindIt.Forms;

partial class StatisticsForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.lblNaslov = new System.Windows.Forms.Label();
        this.lblUkupnoPredmetaCaption = new System.Windows.Forms.Label();
        this.lblUkupnoPredmetaValue = new System.Windows.Forms.Label();
        this.lblIzgubljenoCaption = new System.Windows.Forms.Label();
        this.lblIzgubljenoValue = new System.Windows.Forms.Label();
        this.lblNadjenoCaption = new System.Windows.Forms.Label();
        this.lblNadjenoValue = new System.Windows.Forms.Label();
        this.lblAktivnoCaption = new System.Windows.Forms.Label();
        this.lblAktivnoValue = new System.Windows.Forms.Label();
        this.lblPronadjenoCaption = new System.Windows.Forms.Label();
        this.lblPronadjenoValue = new System.Windows.Forms.Label();
        this.lblVracenoCaption = new System.Windows.Forms.Label();
        this.lblVracenoValue = new System.Windows.Forms.Label();
        this.lblKorisnikaCaption = new System.Windows.Forms.Label();
        this.lblKorisnikaValue = new System.Windows.Forms.Label();
        this.lblPoklapanjaCaption = new System.Windows.Forms.Label();
        this.lblPoklapanjaValue = new System.Windows.Forms.Label();
        this.lblPotvrdjenoCaption = new System.Windows.Forms.Label();
        this.lblPotvrdjenoValue = new System.Windows.Forms.Label();
        this.lblUspehCaption = new System.Windows.Forms.Label();
        this.lblUspehValue = new System.Windows.Forms.Label();
        this.lblPoklapanjaProcenatCaption = new System.Windows.Forms.Label();
        this.lblPoklapanjaProcenatValue = new System.Windows.Forms.Label();
        this.tabStatistika = new System.Windows.Forms.TabControl();
        this.tabKategorije = new System.Windows.Forms.TabPage();
        this.dgvKategorije = new System.Windows.Forms.DataGridView();
        this.tabLokacije = new System.Windows.Forms.TabPage();
        this.dgvLokacije = new System.Windows.Forms.DataGridView();
        this.tabMeseci = new System.Windows.Forms.TabPage();
        this.dgvMeseci = new System.Windows.Forms.DataGridView();
        this.lblPoruka = new System.Windows.Forms.Label();
        this.btnOsvezi = new System.Windows.Forms.Button();
        this.btnIzveziCsv = new System.Windows.Forms.Button();
        this.btnZatvori = new System.Windows.Forms.Button();
        this.tabStatistika.SuspendLayout();
        this.tabKategorije.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvKategorije)).BeginInit();
        this.tabLokacije.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvLokacije)).BeginInit();
        this.tabMeseci.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvMeseci)).BeginInit();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(20, 12);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(105, 30);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "Statistika";
        // 
        // lblUkupnoPredmetaCaption
        // 
        this.lblUkupnoPredmetaCaption.AutoSize = true;
        this.lblUkupnoPredmetaCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblUkupnoPredmetaCaption.Location = new System.Drawing.Point(20, 52);
        this.lblUkupnoPredmetaCaption.Name = "lblUkupnoPredmetaCaption";
        this.lblUkupnoPredmetaCaption.Size = new System.Drawing.Size(94, 15);
        this.lblUkupnoPredmetaCaption.TabIndex = 1;
        this.lblUkupnoPredmetaCaption.Text = "Ukupno predmeta:";
        // 
        // lblUkupnoPredmetaValue
        // 
        this.lblUkupnoPredmetaValue.AutoSize = true;
        this.lblUkupnoPredmetaValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblUkupnoPredmetaValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblUkupnoPredmetaValue.Location = new System.Drawing.Point(145, 52);
        this.lblUkupnoPredmetaValue.Name = "lblUkupnoPredmetaValue";
        this.lblUkupnoPredmetaValue.Size = new System.Drawing.Size(14, 15);
        this.lblUkupnoPredmetaValue.TabIndex = 2;
        this.lblUkupnoPredmetaValue.Text = "0";
        // 
        // lblIzgubljenoCaption
        // 
        this.lblIzgubljenoCaption.AutoSize = true;
        this.lblIzgubljenoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblIzgubljenoCaption.Location = new System.Drawing.Point(250, 52);
        this.lblIzgubljenoCaption.Name = "lblIzgubljenoCaption";
        this.lblIzgubljenoCaption.Size = new System.Drawing.Size(63, 15);
        this.lblIzgubljenoCaption.TabIndex = 3;
        this.lblIzgubljenoCaption.Text = "Izgubljeno:";
        // 
        // lblIzgubljenoValue
        // 
        this.lblIzgubljenoValue.AutoSize = true;
        this.lblIzgubljenoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblIzgubljenoValue.ForeColor = System.Drawing.Color.Firebrick;
        this.lblIzgubljenoValue.Location = new System.Drawing.Point(335, 52);
        this.lblIzgubljenoValue.Name = "lblIzgubljenoValue";
        this.lblIzgubljenoValue.Size = new System.Drawing.Size(14, 15);
        this.lblIzgubljenoValue.TabIndex = 4;
        this.lblIzgubljenoValue.Text = "0";
        // 
        // lblNadjenoCaption
        // 
        this.lblNadjenoCaption.AutoSize = true;
        this.lblNadjenoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblNadjenoCaption.Location = new System.Drawing.Point(430, 52);
        this.lblNadjenoCaption.Name = "lblNadjenoCaption";
        this.lblNadjenoCaption.Size = new System.Drawing.Size(54, 15);
        this.lblNadjenoCaption.TabIndex = 5;
        this.lblNadjenoCaption.Text = "Nađeno:";
        // 
        // lblNadjenoValue
        // 
        this.lblNadjenoValue.AutoSize = true;
        this.lblNadjenoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblNadjenoValue.ForeColor = System.Drawing.Color.SeaGreen;
        this.lblNadjenoValue.Location = new System.Drawing.Point(505, 52);
        this.lblNadjenoValue.Name = "lblNadjenoValue";
        this.lblNadjenoValue.Size = new System.Drawing.Size(14, 15);
        this.lblNadjenoValue.TabIndex = 6;
        this.lblNadjenoValue.Text = "0";
        // 
        // lblAktivnoCaption
        // 
        this.lblAktivnoCaption.AutoSize = true;
        this.lblAktivnoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblAktivnoCaption.Location = new System.Drawing.Point(600, 52);
        this.lblAktivnoCaption.Name = "lblAktivnoCaption";
        this.lblAktivnoCaption.Size = new System.Drawing.Size(50, 15);
        this.lblAktivnoCaption.TabIndex = 7;
        this.lblAktivnoCaption.Text = "Aktivno:";
        // 
        // lblAktivnoValue
        // 
        this.lblAktivnoValue.AutoSize = true;
        this.lblAktivnoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblAktivnoValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblAktivnoValue.Location = new System.Drawing.Point(675, 52);
        this.lblAktivnoValue.Name = "lblAktivnoValue";
        this.lblAktivnoValue.Size = new System.Drawing.Size(14, 15);
        this.lblAktivnoValue.TabIndex = 8;
        this.lblAktivnoValue.Text = "0";
        // 
        // lblPronadjenoCaption
        // 
        this.lblPronadjenoCaption.AutoSize = true;
        this.lblPronadjenoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblPronadjenoCaption.Location = new System.Drawing.Point(770, 52);
        this.lblPronadjenoCaption.Name = "lblPronadjenoCaption";
        this.lblPronadjenoCaption.Size = new System.Drawing.Size(66, 15);
        this.lblPronadjenoCaption.TabIndex = 9;
        this.lblPronadjenoCaption.Text = "Pronađeno:";
        // 
        // lblPronadjenoValue
        // 
        this.lblPronadjenoValue.AutoSize = true;
        this.lblPronadjenoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPronadjenoValue.ForeColor = System.Drawing.Color.SeaGreen;
        this.lblPronadjenoValue.Location = new System.Drawing.Point(860, 52);
        this.lblPronadjenoValue.Name = "lblPronadjenoValue";
        this.lblPronadjenoValue.Size = new System.Drawing.Size(14, 15);
        this.lblPronadjenoValue.TabIndex = 10;
        this.lblPronadjenoValue.Text = "0";
        // 
        // lblVracenoCaption
        // 
        this.lblVracenoCaption.AutoSize = true;
        this.lblVracenoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblVracenoCaption.Location = new System.Drawing.Point(20, 80);
        this.lblVracenoCaption.Name = "lblVracenoCaption";
        this.lblVracenoCaption.Size = new System.Drawing.Size(54, 15);
        this.lblVracenoCaption.TabIndex = 11;
        this.lblVracenoCaption.Text = "Vraćeno:";
        // 
        // lblVracenoValue
        // 
        this.lblVracenoValue.AutoSize = true;
        this.lblVracenoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblVracenoValue.ForeColor = System.Drawing.Color.SlateGray;
        this.lblVracenoValue.Location = new System.Drawing.Point(145, 80);
        this.lblVracenoValue.Name = "lblVracenoValue";
        this.lblVracenoValue.Size = new System.Drawing.Size(14, 15);
        this.lblVracenoValue.TabIndex = 12;
        this.lblVracenoValue.Text = "0";
        // 
        // lblKorisnikaCaption
        // 
        this.lblKorisnikaCaption.AutoSize = true;
        this.lblKorisnikaCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblKorisnikaCaption.Location = new System.Drawing.Point(250, 80);
        this.lblKorisnikaCaption.Name = "lblKorisnikaCaption";
        this.lblKorisnikaCaption.Size = new System.Drawing.Size(57, 15);
        this.lblKorisnikaCaption.TabIndex = 13;
        this.lblKorisnikaCaption.Text = "Korisnika:";
        // 
        // lblKorisnikaValue
        // 
        this.lblKorisnikaValue.AutoSize = true;
        this.lblKorisnikaValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblKorisnikaValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblKorisnikaValue.Location = new System.Drawing.Point(335, 80);
        this.lblKorisnikaValue.Name = "lblKorisnikaValue";
        this.lblKorisnikaValue.Size = new System.Drawing.Size(14, 15);
        this.lblKorisnikaValue.TabIndex = 14;
        this.lblKorisnikaValue.Text = "0";
        // 
        // lblPoklapanjaCaption
        // 
        this.lblPoklapanjaCaption.AutoSize = true;
        this.lblPoklapanjaCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoklapanjaCaption.Location = new System.Drawing.Point(430, 80);
        this.lblPoklapanjaCaption.Name = "lblPoklapanjaCaption";
        this.lblPoklapanjaCaption.Size = new System.Drawing.Size(69, 15);
        this.lblPoklapanjaCaption.TabIndex = 15;
        this.lblPoklapanjaCaption.Text = "Poklapanja:";
        // 
        // lblPoklapanjaValue
        // 
        this.lblPoklapanjaValue.AutoSize = true;
        this.lblPoklapanjaValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPoklapanjaValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblPoklapanjaValue.Location = new System.Drawing.Point(505, 80);
        this.lblPoklapanjaValue.Name = "lblPoklapanjaValue";
        this.lblPoklapanjaValue.Size = new System.Drawing.Size(14, 15);
        this.lblPoklapanjaValue.TabIndex = 16;
        this.lblPoklapanjaValue.Text = "0";
        // 
        // lblPotvrdjenoCaption
        // 
        this.lblPotvrdjenoCaption.AutoSize = true;
        this.lblPotvrdjenoCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblPotvrdjenoCaption.Location = new System.Drawing.Point(600, 80);
        this.lblPotvrdjenoCaption.Name = "lblPotvrdjenoCaption";
        this.lblPotvrdjenoCaption.Size = new System.Drawing.Size(69, 15);
        this.lblPotvrdjenoCaption.TabIndex = 17;
        this.lblPotvrdjenoCaption.Text = "Potvrđeno:";
        // 
        // lblPotvrdjenoValue
        // 
        this.lblPotvrdjenoValue.AutoSize = true;
        this.lblPotvrdjenoValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPotvrdjenoValue.ForeColor = System.Drawing.Color.SeaGreen;
        this.lblPotvrdjenoValue.Location = new System.Drawing.Point(675, 80);
        this.lblPotvrdjenoValue.Name = "lblPotvrdjenoValue";
        this.lblPotvrdjenoValue.Size = new System.Drawing.Size(14, 15);
        this.lblPotvrdjenoValue.TabIndex = 18;
        this.lblPotvrdjenoValue.Text = "0";
        // 
        // lblUspehCaption
        // 
        this.lblUspehCaption.AutoSize = true;
        this.lblUspehCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblUspehCaption.Location = new System.Drawing.Point(770, 80);
        this.lblUspehCaption.Name = "lblUspehCaption";
        this.lblUspehCaption.Size = new System.Drawing.Size(81, 15);
        this.lblUspehCaption.TabIndex = 19;
        this.lblUspehCaption.Text = "Vraćeno (%):";
        // 
        // lblUspehValue
        // 
        this.lblUspehValue.AutoSize = true;
        this.lblUspehValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblUspehValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblUspehValue.Location = new System.Drawing.Point(860, 80);
        this.lblUspehValue.Name = "lblUspehValue";
        this.lblUspehValue.Size = new System.Drawing.Size(28, 15);
        this.lblUspehValue.TabIndex = 20;
        this.lblUspehValue.Text = "0,00";
        // 
        // lblPoklapanjaProcenatCaption
        // 
        this.lblPoklapanjaProcenatCaption.AutoSize = true;
        this.lblPoklapanjaProcenatCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoklapanjaProcenatCaption.Location = new System.Drawing.Point(20, 108);
        this.lblPoklapanjaProcenatCaption.Name = "lblPoklapanjaProcenatCaption";
        this.lblPoklapanjaProcenatCaption.Size = new System.Drawing.Size(153, 15);
        this.lblPoklapanjaProcenatCaption.TabIndex = 21;
        this.lblPoklapanjaProcenatCaption.Text = "Uspešnost poklapanja (%):";
        // 
        // lblPoklapanjaProcenatValue
        // 
        this.lblPoklapanjaProcenatValue.AutoSize = true;
        this.lblPoklapanjaProcenatValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblPoklapanjaProcenatValue.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblPoklapanjaProcenatValue.Location = new System.Drawing.Point(180, 108);
        this.lblPoklapanjaProcenatValue.Name = "lblPoklapanjaProcenatValue";
        this.lblPoklapanjaProcenatValue.Size = new System.Drawing.Size(28, 15);
        this.lblPoklapanjaProcenatValue.TabIndex = 22;
        this.lblPoklapanjaProcenatValue.Text = "0,00";
        // 
        // tabStatistika
        // 
        this.tabStatistika.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.tabStatistika.Controls.Add(this.tabKategorije);
        this.tabStatistika.Controls.Add(this.tabLokacije);
        this.tabStatistika.Controls.Add(this.tabMeseci);
        this.tabStatistika.Location = new System.Drawing.Point(20, 145);
        this.tabStatistika.Name = "tabStatistika";
        this.tabStatistika.SelectedIndex = 0;
        this.tabStatistika.Size = new System.Drawing.Size(960, 470);
        this.tabStatistika.TabIndex = 23;
        // 
        // tabKategorije
        // 
        this.tabKategorije.Controls.Add(this.dgvKategorije);
        this.tabKategorije.Location = new System.Drawing.Point(4, 24);
        this.tabKategorije.Name = "tabKategorije";
        this.tabKategorije.Padding = new System.Windows.Forms.Padding(3);
        this.tabKategorije.Size = new System.Drawing.Size(952, 442);
        this.tabKategorije.TabIndex = 0;
        this.tabKategorije.Text = "Po kategorijama";
        this.tabKategorije.UseVisualStyleBackColor = true;
        // 
        // dgvKategorije
        // 
        this.dgvKategorije.AllowUserToAddRows = false;
        this.dgvKategorije.AllowUserToDeleteRows = false;
        this.dgvKategorije.AllowUserToResizeRows = false;
        this.dgvKategorije.BackgroundColor = System.Drawing.Color.White;
        this.dgvKategorije.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvKategorije.ColumnHeadersHeight = 34;
        this.dgvKategorije.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvKategorije.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvKategorije.Location = new System.Drawing.Point(3, 3);
        this.dgvKategorije.MultiSelect = false;
        this.dgvKategorije.Name = "dgvKategorije";
        this.dgvKategorije.ReadOnly = true;
        this.dgvKategorije.RowHeadersVisible = false;
        this.dgvKategorije.RowTemplate.Height = 28;
        this.dgvKategorije.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvKategorije.Size = new System.Drawing.Size(946, 436);
        this.dgvKategorije.TabIndex = 0;
        // 
        // tabLokacije
        // 
        this.tabLokacije.Controls.Add(this.dgvLokacije);
        this.tabLokacije.Location = new System.Drawing.Point(4, 24);
        this.tabLokacije.Name = "tabLokacije";
        this.tabLokacije.Padding = new System.Windows.Forms.Padding(3);
        this.tabLokacije.Size = new System.Drawing.Size(952, 442);
        this.tabLokacije.TabIndex = 1;
        this.tabLokacije.Text = "Po lokacijama";
        this.tabLokacije.UseVisualStyleBackColor = true;
        // 
        // dgvLokacije
        // 
        this.dgvLokacije.AllowUserToAddRows = false;
        this.dgvLokacije.AllowUserToDeleteRows = false;
        this.dgvLokacije.AllowUserToResizeRows = false;
        this.dgvLokacije.BackgroundColor = System.Drawing.Color.White;
        this.dgvLokacije.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvLokacije.ColumnHeadersHeight = 34;
        this.dgvLokacije.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvLokacije.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvLokacije.Location = new System.Drawing.Point(3, 3);
        this.dgvLokacije.MultiSelect = false;
        this.dgvLokacije.Name = "dgvLokacije";
        this.dgvLokacije.ReadOnly = true;
        this.dgvLokacije.RowHeadersVisible = false;
        this.dgvLokacije.RowTemplate.Height = 28;
        this.dgvLokacije.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvLokacije.Size = new System.Drawing.Size(946, 436);
        this.dgvLokacije.TabIndex = 0;
        // 
        // tabMeseci
        // 
        this.tabMeseci.Controls.Add(this.dgvMeseci);
        this.tabMeseci.Location = new System.Drawing.Point(4, 24);
        this.tabMeseci.Name = "tabMeseci";
        this.tabMeseci.Padding = new System.Windows.Forms.Padding(3);
        this.tabMeseci.Size = new System.Drawing.Size(952, 442);
        this.tabMeseci.TabIndex = 2;
        this.tabMeseci.Text = "Po mesecima";
        this.tabMeseci.UseVisualStyleBackColor = true;
        // 
        // dgvMeseci
        // 
        this.dgvMeseci.AllowUserToAddRows = false;
        this.dgvMeseci.AllowUserToDeleteRows = false;
        this.dgvMeseci.AllowUserToResizeRows = false;
        this.dgvMeseci.BackgroundColor = System.Drawing.Color.White;
        this.dgvMeseci.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvMeseci.ColumnHeadersHeight = 34;
        this.dgvMeseci.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvMeseci.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvMeseci.Location = new System.Drawing.Point(3, 3);
        this.dgvMeseci.MultiSelect = false;
        this.dgvMeseci.Name = "dgvMeseci";
        this.dgvMeseci.ReadOnly = true;
        this.dgvMeseci.RowHeadersVisible = false;
        this.dgvMeseci.RowTemplate.Height = 28;
        this.dgvMeseci.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvMeseci.Size = new System.Drawing.Size(946, 436);
        this.dgvMeseci.TabIndex = 0;
        // 
        // lblPoruka
        // 
        this.lblPoruka.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblPoruka.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoruka.Location = new System.Drawing.Point(296, 638);
        this.lblPoruka.Name = "lblPoruka";
        this.lblPoruka.Size = new System.Drawing.Size(550, 20);
        this.lblPoruka.TabIndex = 22;
        this.lblPoruka.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnOsvezi
        // 
        this.btnOsvezi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnOsvezi.Location = new System.Drawing.Point(20, 630);
        this.btnOsvezi.Name = "btnOsvezi";
        this.btnOsvezi.Size = new System.Drawing.Size(110, 36);
        this.btnOsvezi.TabIndex = 23;
        this.btnOsvezi.Text = "Osveži";
        this.btnOsvezi.UseVisualStyleBackColor = true;
        this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click);
        // 
        // btnIzveziCsv
        // 
        this.btnIzveziCsv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.btnIzveziCsv.Location = new System.Drawing.Point(140, 630);
        this.btnIzveziCsv.Name = "btnIzveziCsv";
        this.btnIzveziCsv.Size = new System.Drawing.Size(140, 36);
        this.btnIzveziCsv.TabIndex = 24;
        this.btnIzveziCsv.Text = "Izvezi u CSV";
        this.btnIzveziCsv.UseVisualStyleBackColor = true;
        this.btnIzveziCsv.Click += new System.EventHandler(this.btnIzveziCsv_Click);
        // 
        // btnZatvori
        // 
        this.btnZatvori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnZatvori.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnZatvori.Location = new System.Drawing.Point(860, 630);
        this.btnZatvori.Name = "btnZatvori";
        this.btnZatvori.Size = new System.Drawing.Size(120, 36);
        this.btnZatvori.TabIndex = 25;
        this.btnZatvori.Text = "Zatvori";
        this.btnZatvori.UseVisualStyleBackColor = true;
        // 
        // StatisticsForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnZatvori;
        this.ClientSize = new System.Drawing.Size(1000, 680);
        this.Controls.Add(this.btnZatvori);
        this.Controls.Add(this.btnIzveziCsv);
        this.Controls.Add(this.btnOsvezi);
        this.Controls.Add(this.lblPoruka);
        this.Controls.Add(this.tabStatistika);
        this.Controls.Add(this.lblPoklapanjaProcenatValue);
        this.Controls.Add(this.lblPoklapanjaProcenatCaption);
        this.Controls.Add(this.lblUspehValue);
        this.Controls.Add(this.lblUspehCaption);
        this.Controls.Add(this.lblPotvrdjenoValue);
        this.Controls.Add(this.lblPotvrdjenoCaption);
        this.Controls.Add(this.lblPoklapanjaValue);
        this.Controls.Add(this.lblPoklapanjaCaption);
        this.Controls.Add(this.lblKorisnikaValue);
        this.Controls.Add(this.lblKorisnikaCaption);
        this.Controls.Add(this.lblVracenoValue);
        this.Controls.Add(this.lblVracenoCaption);
        this.Controls.Add(this.lblPronadjenoValue);
        this.Controls.Add(this.lblPronadjenoCaption);
        this.Controls.Add(this.lblAktivnoValue);
        this.Controls.Add(this.lblAktivnoCaption);
        this.Controls.Add(this.lblNadjenoValue);
        this.Controls.Add(this.lblNadjenoCaption);
        this.Controls.Add(this.lblIzgubljenoValue);
        this.Controls.Add(this.lblIzgubljenoCaption);
        this.Controls.Add(this.lblUkupnoPredmetaValue);
        this.Controls.Add(this.lblUkupnoPredmetaCaption);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(900, 600);
        this.Name = "StatisticsForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "FindIt - statistika";
        this.Load += new System.EventHandler(this.StatisticsForm_Load);
        this.tabStatistika.ResumeLayout(false);
        this.tabKategorije.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvKategorije)).EndInit();
        this.tabLokacije.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvLokacije)).EndInit();
        this.tabMeseci.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvMeseci)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblUkupnoPredmetaCaption;
    private System.Windows.Forms.Label lblUkupnoPredmetaValue;
    private System.Windows.Forms.Label lblIzgubljenoCaption;
    private System.Windows.Forms.Label lblIzgubljenoValue;
    private System.Windows.Forms.Label lblNadjenoCaption;
    private System.Windows.Forms.Label lblNadjenoValue;
    private System.Windows.Forms.Label lblAktivnoCaption;
    private System.Windows.Forms.Label lblAktivnoValue;
    private System.Windows.Forms.Label lblPronadjenoCaption;
    private System.Windows.Forms.Label lblPronadjenoValue;
    private System.Windows.Forms.Label lblVracenoCaption;
    private System.Windows.Forms.Label lblVracenoValue;
    private System.Windows.Forms.Label lblKorisnikaCaption;
    private System.Windows.Forms.Label lblKorisnikaValue;
    private System.Windows.Forms.Label lblPoklapanjaCaption;
    private System.Windows.Forms.Label lblPoklapanjaValue;
    private System.Windows.Forms.Label lblPotvrdjenoCaption;
    private System.Windows.Forms.Label lblPotvrdjenoValue;
    private System.Windows.Forms.Label lblUspehCaption;
    private System.Windows.Forms.Label lblUspehValue;
    private System.Windows.Forms.Label lblPoklapanjaProcenatCaption;
    private System.Windows.Forms.Label lblPoklapanjaProcenatValue;
    private System.Windows.Forms.TabControl tabStatistika;
    private System.Windows.Forms.TabPage tabKategorije;
    private System.Windows.Forms.DataGridView dgvKategorije;
    private System.Windows.Forms.TabPage tabLokacije;
    private System.Windows.Forms.DataGridView dgvLokacije;
    private System.Windows.Forms.TabPage tabMeseci;
    private System.Windows.Forms.DataGridView dgvMeseci;
    private System.Windows.Forms.Label lblPoruka;
    private System.Windows.Forms.Button btnOsvezi;
    private System.Windows.Forms.Button btnIzveziCsv;
    private System.Windows.Forms.Button btnZatvori;
}
