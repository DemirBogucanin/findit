#nullable disable

namespace FindIt.Forms;

partial class MainForm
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
        this.pnlTop = new System.Windows.Forms.Panel();
        this.lblNaslov = new System.Windows.Forms.Label();
        this.lblKorisnik = new System.Windows.Forms.Label();
        this.btnOdjava = new System.Windows.Forms.Button();
        this.pnlAkcije = new System.Windows.Forms.Panel();
        this.btnNovi = new System.Windows.Forms.Button();
        this.btnIzmeni = new System.Windows.Forms.Button();
        this.btnObrisi = new System.Windows.Forms.Button();
        this.btnOsvezi = new System.Windows.Forms.Button();
        this.btnPoklapanja = new System.Windows.Forms.Button();
        this.btnVraceno = new System.Windows.Forms.Button();
        this.btnStatistika = new System.Windows.Forms.Button();
        this.chkSamoMoji = new System.Windows.Forms.CheckBox();
        this.lblPoruka = new System.Windows.Forms.Label();
        this.pnlFilter = new System.Windows.Forms.Panel();
        this.lblPretraga = new System.Windows.Forms.Label();
        this.txtPretraga = new System.Windows.Forms.TextBox();
        this.lblKategorijaFilter = new System.Windows.Forms.Label();
        this.cmbKategorijaFilter = new System.Windows.Forms.ComboBox();
        this.lblLokacijaFilter = new System.Windows.Forms.Label();
        this.cmbLokacijaFilter = new System.Windows.Forms.ComboBox();
        this.lblTipFilter = new System.Windows.Forms.Label();
        this.cmbTipFilter = new System.Windows.Forms.ComboBox();
        this.lblStatusFilter = new System.Windows.Forms.Label();
        this.cmbStatusFilter = new System.Windows.Forms.ComboBox();
        this.lblDatumOd = new System.Windows.Forms.Label();
        this.dtpOd = new System.Windows.Forms.DateTimePicker();
        this.lblDatumDo = new System.Windows.Forms.Label();
        this.dtpDo = new System.Windows.Forms.DateTimePicker();
        this.btnResetFilter = new System.Windows.Forms.Button();
        this.dgvPredmeti = new System.Windows.Forms.DataGridView();
        this.lblUkupno = new System.Windows.Forms.Label();
        this.lblPomoc = new System.Windows.Forms.Label();
        this.pnlTop.SuspendLayout();
        this.pnlAkcije.SuspendLayout();
        this.pnlFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPredmeti)).BeginInit();
        this.SuspendLayout();
        // 
        // pnlTop
        // 
        this.pnlTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlTop.BackColor = System.Drawing.Color.White;
        this.pnlTop.Controls.Add(this.btnOdjava);
        this.pnlTop.Controls.Add(this.lblKorisnik);
        this.pnlTop.Controls.Add(this.lblNaslov);
        this.pnlTop.Location = new System.Drawing.Point(0, 0);
        this.pnlTop.Name = "pnlTop";
        this.pnlTop.Size = new System.Drawing.Size(1120, 64);
        this.pnlTop.TabIndex = 0;
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(20, 13);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(95, 37);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "FindIt";
        // 
        // lblKorisnik
        // 
        this.lblKorisnik.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right))));
        this.lblKorisnik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblKorisnik.ForeColor = System.Drawing.Color.DimGray;
        this.lblKorisnik.Location = new System.Drawing.Point(600, 22);
        this.lblKorisnik.Name = "lblKorisnik";
        this.lblKorisnik.Size = new System.Drawing.Size(365, 24);
        this.lblKorisnik.TabIndex = 1;
        this.lblKorisnik.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // btnOdjava
        // 
        this.btnOdjava.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right))));
        this.btnOdjava.Location = new System.Drawing.Point(980, 17);
        this.btnOdjava.Name = "btnOdjava";
        this.btnOdjava.Size = new System.Drawing.Size(120, 32);
        this.btnOdjava.TabIndex = 2;
        this.btnOdjava.Text = "Odjavi se";
        this.btnOdjava.UseVisualStyleBackColor = true;
        this.btnOdjava.Click += new System.EventHandler(this.btnOdjava_Click);
        // 
        // pnlAkcije
        // 
        this.pnlAkcije.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlAkcije.Controls.Add(this.lblPoruka);
        this.pnlAkcije.Controls.Add(this.chkSamoMoji);
        this.pnlAkcije.Controls.Add(this.btnStatistika);
        this.pnlAkcije.Controls.Add(this.btnVraceno);
        this.pnlAkcije.Controls.Add(this.btnPoklapanja);
        this.pnlAkcije.Controls.Add(this.btnOsvezi);
        this.pnlAkcije.Controls.Add(this.btnObrisi);
        this.pnlAkcije.Controls.Add(this.btnIzmeni);
        this.pnlAkcije.Controls.Add(this.btnNovi);
        this.pnlAkcije.Location = new System.Drawing.Point(0, 64);
        this.pnlAkcije.Name = "pnlAkcije";
        this.pnlAkcije.Size = new System.Drawing.Size(1120, 54);
        this.pnlAkcije.TabIndex = 1;
        // 
        // btnNovi
        // 
        this.btnNovi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnNovi.Location = new System.Drawing.Point(20, 10);
        this.btnNovi.Name = "btnNovi";
        this.btnNovi.Size = new System.Drawing.Size(100, 34);
        this.btnNovi.TabIndex = 0;
        this.btnNovi.Text = "Novi predmet";
        this.btnNovi.UseVisualStyleBackColor = true;
        this.btnNovi.Click += new System.EventHandler(this.btnNovi_Click);
        // 
        // btnIzmeni
        // 
        this.btnIzmeni.Location = new System.Drawing.Point(128, 10);
        this.btnIzmeni.Name = "btnIzmeni";
        this.btnIzmeni.Size = new System.Drawing.Size(100, 34);
        this.btnIzmeni.TabIndex = 1;
        this.btnIzmeni.Text = "Izmeni";
        this.btnIzmeni.UseVisualStyleBackColor = true;
        this.btnIzmeni.Click += new System.EventHandler(this.btnIzmeni_Click);
        // 
        // btnObrisi
        // 
        this.btnObrisi.Location = new System.Drawing.Point(236, 10);
        this.btnObrisi.Name = "btnObrisi";
        this.btnObrisi.Size = new System.Drawing.Size(100, 34);
        this.btnObrisi.TabIndex = 2;
        this.btnObrisi.Text = "Obriši";
        this.btnObrisi.UseVisualStyleBackColor = true;
        this.btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);
        // 
        // btnOsvezi
        // 
        this.btnOsvezi.Location = new System.Drawing.Point(344, 10);
        this.btnOsvezi.Name = "btnOsvezi";
        this.btnOsvezi.Size = new System.Drawing.Size(90, 34);
        this.btnOsvezi.TabIndex = 3;
        this.btnOsvezi.Text = "Osveži";
        this.btnOsvezi.UseVisualStyleBackColor = true;
        this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click);
        // 
        // btnPoklapanja
        // 
        this.btnPoklapanja.Location = new System.Drawing.Point(442, 10);
        this.btnPoklapanja.Name = "btnPoklapanja";
        this.btnPoklapanja.Size = new System.Drawing.Size(110, 34);
        this.btnPoklapanja.TabIndex = 4;
        this.btnPoklapanja.Text = "Poklapanja";
        this.btnPoklapanja.UseVisualStyleBackColor = true;
        this.btnPoklapanja.Click += new System.EventHandler(this.btnPoklapanja_Click);
        // 
        // btnVraceno
        // 
        this.btnVraceno.Location = new System.Drawing.Point(560, 10);
        this.btnVraceno.Name = "btnVraceno";
        this.btnVraceno.Size = new System.Drawing.Size(90, 34);
        this.btnVraceno.TabIndex = 5;
        this.btnVraceno.Text = "Vraćen";
        this.btnVraceno.UseVisualStyleBackColor = true;
        this.btnVraceno.Click += new System.EventHandler(this.btnVraceno_Click);
        // 
        // btnStatistika
        // 
        this.btnStatistika.Location = new System.Drawing.Point(658, 10);
        this.btnStatistika.Name = "btnStatistika";
        this.btnStatistika.Size = new System.Drawing.Size(90, 34);
        this.btnStatistika.TabIndex = 6;
        this.btnStatistika.Text = "Statistika";
        this.btnStatistika.UseVisualStyleBackColor = true;
        this.btnStatistika.Click += new System.EventHandler(this.btnStatistika_Click);
        // 
        // chkSamoMoji
        // 
        this.chkSamoMoji.AutoSize = true;
        this.chkSamoMoji.Location = new System.Drawing.Point(766, 18);
        this.chkSamoMoji.Name = "chkSamoMoji";
        this.chkSamoMoji.Size = new System.Drawing.Size(85, 19);
        this.chkSamoMoji.TabIndex = 7;
        this.chkSamoMoji.Text = "Samo moji";
        this.chkSamoMoji.UseVisualStyleBackColor = true;
        this.chkSamoMoji.CheckedChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblPoruka
        // 
        this.lblPoruka.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
        this.lblPoruka.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoruka.Location = new System.Drawing.Point(860, 19);
        this.lblPoruka.Name = "lblPoruka";
        this.lblPoruka.Size = new System.Drawing.Size(240, 18);
        this.lblPoruka.TabIndex = 8;
        this.lblPoruka.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // pnlFilter
        // 
        this.pnlFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.pnlFilter.BackColor = System.Drawing.Color.White;
        this.pnlFilter.Controls.Add(this.btnResetFilter);
        this.pnlFilter.Controls.Add(this.dtpDo);
        this.pnlFilter.Controls.Add(this.lblDatumDo);
        this.pnlFilter.Controls.Add(this.dtpOd);
        this.pnlFilter.Controls.Add(this.lblDatumOd);
        this.pnlFilter.Controls.Add(this.cmbStatusFilter);
        this.pnlFilter.Controls.Add(this.lblStatusFilter);
        this.pnlFilter.Controls.Add(this.cmbTipFilter);
        this.pnlFilter.Controls.Add(this.lblTipFilter);
        this.pnlFilter.Controls.Add(this.cmbLokacijaFilter);
        this.pnlFilter.Controls.Add(this.lblLokacijaFilter);
        this.pnlFilter.Controls.Add(this.cmbKategorijaFilter);
        this.pnlFilter.Controls.Add(this.lblKategorijaFilter);
        this.pnlFilter.Controls.Add(this.txtPretraga);
        this.pnlFilter.Controls.Add(this.lblPretraga);
        this.pnlFilter.Location = new System.Drawing.Point(0, 118);
        this.pnlFilter.Name = "pnlFilter";
        this.pnlFilter.Size = new System.Drawing.Size(1120, 78);
        this.pnlFilter.TabIndex = 2;
        // 
        // lblPretraga
        // 
        this.lblPretraga.AutoSize = true;
        this.lblPretraga.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblPretraga.ForeColor = System.Drawing.Color.DimGray;
        this.lblPretraga.Location = new System.Drawing.Point(20, 6);
        this.lblPretraga.Name = "lblPretraga";
        this.lblPretraga.Size = new System.Drawing.Size(92, 13);
        this.lblPretraga.TabIndex = 0;
        this.lblPretraga.Text = "Pretraga (naziv/opis)";
        // 
        // txtPretraga
        // 
        this.txtPretraga.Location = new System.Drawing.Point(20, 24);
        this.txtPretraga.Name = "txtPretraga";
        this.txtPretraga.PlaceholderText = "Unesite deo naziva ili opisa...";
        this.txtPretraga.Size = new System.Drawing.Size(200, 23);
        this.txtPretraga.TabIndex = 1;
        this.txtPretraga.TextChanged += new System.EventHandler(this.txtPretraga_TextChanged);
        // 
        // lblKategorijaFilter
        // 
        this.lblKategorijaFilter.AutoSize = true;
        this.lblKategorijaFilter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblKategorijaFilter.ForeColor = System.Drawing.Color.DimGray;
        this.lblKategorijaFilter.Location = new System.Drawing.Point(230, 6);
        this.lblKategorijaFilter.Name = "lblKategorijaFilter";
        this.lblKategorijaFilter.Size = new System.Drawing.Size(56, 13);
        this.lblKategorijaFilter.TabIndex = 2;
        this.lblKategorijaFilter.Text = "Kategorija";
        // 
        // cmbKategorijaFilter
        // 
        this.cmbKategorijaFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategorijaFilter.FormattingEnabled = true;
        this.cmbKategorijaFilter.Location = new System.Drawing.Point(230, 24);
        this.cmbKategorijaFilter.Name = "cmbKategorijaFilter";
        this.cmbKategorijaFilter.Size = new System.Drawing.Size(140, 23);
        this.cmbKategorijaFilter.TabIndex = 3;
        this.cmbKategorijaFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblLokacijaFilter
        // 
        this.lblLokacijaFilter.AutoSize = true;
        this.lblLokacijaFilter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblLokacijaFilter.ForeColor = System.Drawing.Color.DimGray;
        this.lblLokacijaFilter.Location = new System.Drawing.Point(380, 6);
        this.lblLokacijaFilter.Name = "lblLokacijaFilter";
        this.lblLokacijaFilter.Size = new System.Drawing.Size(47, 13);
        this.lblLokacijaFilter.TabIndex = 4;
        this.lblLokacijaFilter.Text = "Lokacija";
        // 
        // cmbLokacijaFilter
        // 
        this.cmbLokacijaFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbLokacijaFilter.FormattingEnabled = true;
        this.cmbLokacijaFilter.Location = new System.Drawing.Point(380, 24);
        this.cmbLokacijaFilter.Name = "cmbLokacijaFilter";
        this.cmbLokacijaFilter.Size = new System.Drawing.Size(150, 23);
        this.cmbLokacijaFilter.TabIndex = 5;
        this.cmbLokacijaFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblTipFilter
        // 
        this.lblTipFilter.AutoSize = true;
        this.lblTipFilter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblTipFilter.ForeColor = System.Drawing.Color.DimGray;
        this.lblTipFilter.Location = new System.Drawing.Point(540, 6);
        this.lblTipFilter.Name = "lblTipFilter";
        this.lblTipFilter.Size = new System.Drawing.Size(24, 13);
        this.lblTipFilter.TabIndex = 6;
        this.lblTipFilter.Text = "Tip";
        // 
        // cmbTipFilter
        // 
        this.cmbTipFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTipFilter.FormattingEnabled = true;
        this.cmbTipFilter.Location = new System.Drawing.Point(540, 24);
        this.cmbTipFilter.Name = "cmbTipFilter";
        this.cmbTipFilter.Size = new System.Drawing.Size(100, 23);
        this.cmbTipFilter.TabIndex = 7;
        this.cmbTipFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblStatusFilter
        // 
        this.lblStatusFilter.AutoSize = true;
        this.lblStatusFilter.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblStatusFilter.ForeColor = System.Drawing.Color.DimGray;
        this.lblStatusFilter.Location = new System.Drawing.Point(650, 6);
        this.lblStatusFilter.Name = "lblStatusFilter";
        this.lblStatusFilter.Size = new System.Drawing.Size(39, 13);
        this.lblStatusFilter.TabIndex = 8;
        this.lblStatusFilter.Text = "Status";
        // 
        // cmbStatusFilter
        // 
        this.cmbStatusFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatusFilter.FormattingEnabled = true;
        this.cmbStatusFilter.Location = new System.Drawing.Point(650, 24);
        this.cmbStatusFilter.Name = "cmbStatusFilter";
        this.cmbStatusFilter.Size = new System.Drawing.Size(100, 23);
        this.cmbStatusFilter.TabIndex = 9;
        this.cmbStatusFilter.SelectedIndexChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblDatumOd
        // 
        this.lblDatumOd.AutoSize = true;
        this.lblDatumOd.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblDatumOd.ForeColor = System.Drawing.Color.DimGray;
        this.lblDatumOd.Location = new System.Drawing.Point(760, 6);
        this.lblDatumOd.Name = "lblDatumOd";
        this.lblDatumOd.Size = new System.Drawing.Size(58, 13);
        this.lblDatumOd.TabIndex = 10;
        this.lblDatumOd.Text = "Datum od";
        // 
        // dtpOd
        // 
        this.dtpOd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpOd.Location = new System.Drawing.Point(760, 24);
        this.dtpOd.Name = "dtpOd";
        this.dtpOd.ShowCheckBox = true;
        this.dtpOd.Size = new System.Drawing.Size(110, 23);
        this.dtpOd.TabIndex = 11;
        this.dtpOd.ValueChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // lblDatumDo
        // 
        this.lblDatumDo.AutoSize = true;
        this.lblDatumDo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblDatumDo.ForeColor = System.Drawing.Color.DimGray;
        this.lblDatumDo.Location = new System.Drawing.Point(880, 6);
        this.lblDatumDo.Name = "lblDatumDo";
        this.lblDatumDo.Size = new System.Drawing.Size(58, 13);
        this.lblDatumDo.TabIndex = 12;
        this.lblDatumDo.Text = "Datum do";
        // 
        // dtpDo
        // 
        this.dtpDo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDo.Location = new System.Drawing.Point(880, 24);
        this.dtpDo.Name = "dtpDo";
        this.dtpDo.ShowCheckBox = true;
        this.dtpDo.Size = new System.Drawing.Size(110, 23);
        this.dtpDo.TabIndex = 13;
        this.dtpDo.ValueChanged += new System.EventHandler(this.Filter_Changed);
        // 
        // btnResetFilter
        // 
        this.btnResetFilter.Location = new System.Drawing.Point(1000, 22);
        this.btnResetFilter.Name = "btnResetFilter";
        this.btnResetFilter.Size = new System.Drawing.Size(100, 27);
        this.btnResetFilter.TabIndex = 14;
        this.btnResetFilter.Text = "Očisti filter";
        this.btnResetFilter.UseVisualStyleBackColor = true;
        this.btnResetFilter.Click += new System.EventHandler(this.btnResetFilter_Click);
        // 
        // dgvPredmeti
        // 
        this.dgvPredmeti.AllowUserToAddRows = false;
        this.dgvPredmeti.AllowUserToDeleteRows = false;
        this.dgvPredmeti.AllowUserToResizeRows = false;
        this.dgvPredmeti.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvPredmeti.BackgroundColor = System.Drawing.Color.White;
        this.dgvPredmeti.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvPredmeti.ColumnHeadersHeight = 34;
        this.dgvPredmeti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvPredmeti.Location = new System.Drawing.Point(20, 204);
        this.dgvPredmeti.MultiSelect = false;
        this.dgvPredmeti.Name = "dgvPredmeti";
        this.dgvPredmeti.ReadOnly = true;
        this.dgvPredmeti.RowHeadersVisible = false;
        this.dgvPredmeti.RowTemplate.Height = 30;
        this.dgvPredmeti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPredmeti.Size = new System.Drawing.Size(1080, 470);
        this.dgvPredmeti.TabIndex = 3;
        this.dgvPredmeti.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPredmeti_CellDoubleClick);
        this.dgvPredmeti.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPredmeti_CellFormatting);
        this.dgvPredmeti.SelectionChanged += new System.EventHandler(this.dgvPredmeti_SelectionChanged);
        // 
        // lblUkupno
        // 
        this.lblUkupno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblUkupno.AutoSize = true;
        this.lblUkupno.ForeColor = System.Drawing.Color.DimGray;
        this.lblUkupno.Location = new System.Drawing.Point(20, 684);
        this.lblUkupno.Name = "lblUkupno";
        this.lblUkupno.Size = new System.Drawing.Size(0, 15);
        this.lblUkupno.TabIndex = 4;
        // 
        // lblPomoc
        // 
        this.lblPomoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.lblPomoc.ForeColor = System.Drawing.Color.Gray;
        this.lblPomoc.Location = new System.Drawing.Point(820, 684);
        this.lblPomoc.Name = "lblPomoc";
        this.lblPomoc.Size = new System.Drawing.Size(280, 15);
        this.lblPomoc.TabIndex = 5;
        this.lblPomoc.Text = "Dvoklik na red otvara izmenu";
        this.lblPomoc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
        this.ClientSize = new System.Drawing.Size(1120, 720);
        this.Controls.Add(this.lblPomoc);
        this.Controls.Add(this.lblUkupno);
        this.Controls.Add(this.dgvPredmeti);
        this.Controls.Add(this.pnlFilter);
        this.Controls.Add(this.pnlAkcije);
        this.Controls.Add(this.pnlTop);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1120, 650);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FindIt";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlAkcije.ResumeLayout(false);
        this.pnlAkcije.PerformLayout();
        this.pnlFilter.ResumeLayout(false);
        this.pnlFilter.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPredmeti)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel pnlTop;
    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblKorisnik;
    private System.Windows.Forms.Button btnOdjava;
    private System.Windows.Forms.Panel pnlAkcije;
    private System.Windows.Forms.Button btnNovi;
    private System.Windows.Forms.Button btnIzmeni;
    private System.Windows.Forms.Button btnObrisi;
    private System.Windows.Forms.Button btnOsvezi;
    private System.Windows.Forms.Button btnPoklapanja;
    private System.Windows.Forms.Button btnVraceno;
    private System.Windows.Forms.Button btnStatistika;
    private System.Windows.Forms.CheckBox chkSamoMoji;
    private System.Windows.Forms.Label lblPoruka;
    private System.Windows.Forms.Panel pnlFilter;
    private System.Windows.Forms.Label lblPretraga;
    private System.Windows.Forms.TextBox txtPretraga;
    private System.Windows.Forms.Label lblKategorijaFilter;
    private System.Windows.Forms.ComboBox cmbKategorijaFilter;
    private System.Windows.Forms.Label lblLokacijaFilter;
    private System.Windows.Forms.ComboBox cmbLokacijaFilter;
    private System.Windows.Forms.Label lblTipFilter;
    private System.Windows.Forms.ComboBox cmbTipFilter;
    private System.Windows.Forms.Label lblStatusFilter;
    private System.Windows.Forms.ComboBox cmbStatusFilter;
    private System.Windows.Forms.Label lblDatumOd;
    private System.Windows.Forms.DateTimePicker dtpOd;
    private System.Windows.Forms.Label lblDatumDo;
    private System.Windows.Forms.DateTimePicker dtpDo;
    private System.Windows.Forms.Button btnResetFilter;
    private System.Windows.Forms.DataGridView dgvPredmeti;
    private System.Windows.Forms.Label lblUkupno;
    private System.Windows.Forms.Label lblPomoc;
}
