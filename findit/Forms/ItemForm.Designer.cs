#nullable disable

namespace FindIt.Forms;

partial class ItemForm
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
        this.lblTip = new System.Windows.Forms.Label();
        this.cmbTip = new System.Windows.Forms.ComboBox();
        this.lblNaziv = new System.Windows.Forms.Label();
        this.txtNaziv = new System.Windows.Forms.TextBox();
        this.lblKategorija = new System.Windows.Forms.Label();
        this.cmbKategorija = new System.Windows.Forms.ComboBox();
        this.lblLokacija = new System.Windows.Forms.Label();
        this.cmbLokacija = new System.Windows.Forms.ComboBox();
        this.lblDatum = new System.Windows.Forms.Label();
        this.dtpDatum = new System.Windows.Forms.DateTimePicker();
        this.lblStatus = new System.Windows.Forms.Label();
        this.cmbStatus = new System.Windows.Forms.ComboBox();
        this.lblKontakt = new System.Windows.Forms.Label();
        this.txtKontakt = new System.Windows.Forms.TextBox();
        this.lblOpis = new System.Windows.Forms.Label();
        this.txtOpis = new System.Windows.Forms.TextBox();
        this.lblGreska = new System.Windows.Forms.Label();
        this.btnSacuvaj = new System.Windows.Forms.Button();
        this.btnOtkazi = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(24, 16);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(167, 30);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "Novi predmet";
        // 
        // lblTip
        // 
        this.lblTip.AutoSize = true;
        this.lblTip.Location = new System.Drawing.Point(24, 62);
        this.lblTip.Name = "lblTip";
        this.lblTip.Size = new System.Drawing.Size(24, 15);
        this.lblTip.TabIndex = 1;
        this.lblTip.Text = "Tip";
        // 
        // cmbTip
        // 
        this.cmbTip.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTip.FormattingEnabled = true;
        this.cmbTip.Location = new System.Drawing.Point(150, 58);
        this.cmbTip.Name = "cmbTip";
        this.cmbTip.Size = new System.Drawing.Size(340, 23);
        this.cmbTip.TabIndex = 2;
        // 
        // lblNaziv
        // 
        this.lblNaziv.AutoSize = true;
        this.lblNaziv.Location = new System.Drawing.Point(24, 100);
        this.lblNaziv.Name = "lblNaziv";
        this.lblNaziv.Size = new System.Drawing.Size(39, 15);
        this.lblNaziv.TabIndex = 3;
        this.lblNaziv.Text = "Naziv";
        // 
        // txtNaziv
        // 
        this.txtNaziv.Location = new System.Drawing.Point(150, 96);
        this.txtNaziv.MaxLength = 150;
        this.txtNaziv.Name = "txtNaziv";
        this.txtNaziv.Size = new System.Drawing.Size(340, 23);
        this.txtNaziv.TabIndex = 4;
        // 
        // lblKategorija
        // 
        this.lblKategorija.AutoSize = true;
        this.lblKategorija.Location = new System.Drawing.Point(24, 138);
        this.lblKategorija.Name = "lblKategorija";
        this.lblKategorija.Size = new System.Drawing.Size(62, 15);
        this.lblKategorija.TabIndex = 5;
        this.lblKategorija.Text = "Kategorija";
        // 
        // cmbKategorija
        // 
        this.cmbKategorija.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKategorija.FormattingEnabled = true;
        this.cmbKategorija.Location = new System.Drawing.Point(150, 134);
        this.cmbKategorija.Name = "cmbKategorija";
        this.cmbKategorija.Size = new System.Drawing.Size(340, 23);
        this.cmbKategorija.TabIndex = 6;
        // 
        // lblLokacija
        // 
        this.lblLokacija.AutoSize = true;
        this.lblLokacija.Location = new System.Drawing.Point(24, 176);
        this.lblLokacija.Name = "lblLokacija";
        this.lblLokacija.Size = new System.Drawing.Size(51, 15);
        this.lblLokacija.TabIndex = 7;
        this.lblLokacija.Text = "Lokacija";
        // 
        // cmbLokacija
        // 
        this.cmbLokacija.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbLokacija.FormattingEnabled = true;
        this.cmbLokacija.Location = new System.Drawing.Point(150, 172);
        this.cmbLokacija.Name = "cmbLokacija";
        this.cmbLokacija.Size = new System.Drawing.Size(340, 23);
        this.cmbLokacija.TabIndex = 8;
        // 
        // lblDatum
        // 
        this.lblDatum.AutoSize = true;
        this.lblDatum.Location = new System.Drawing.Point(24, 214);
        this.lblDatum.Name = "lblDatum";
        this.lblDatum.Size = new System.Drawing.Size(44, 15);
        this.lblDatum.TabIndex = 9;
        this.lblDatum.Text = "Datum";
        // 
        // dtpDatum
        // 
        this.dtpDatum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpDatum.Location = new System.Drawing.Point(150, 210);
        this.dtpDatum.Name = "dtpDatum";
        this.dtpDatum.Size = new System.Drawing.Size(340, 23);
        this.dtpDatum.TabIndex = 10;
        // 
        // lblStatus
        // 
        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new System.Drawing.Point(24, 252);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(42, 15);
        this.lblStatus.TabIndex = 11;
        this.lblStatus.Text = "Status";
        // 
        // cmbStatus
        // 
        this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbStatus.FormattingEnabled = true;
        this.cmbStatus.Location = new System.Drawing.Point(150, 248);
        this.cmbStatus.Name = "cmbStatus";
        this.cmbStatus.Size = new System.Drawing.Size(340, 23);
        this.cmbStatus.TabIndex = 12;
        // 
        // lblKontakt
        // 
        this.lblKontakt.AutoSize = true;
        this.lblKontakt.Location = new System.Drawing.Point(24, 290);
        this.lblKontakt.Name = "lblKontakt";
        this.lblKontakt.Size = new System.Drawing.Size(49, 15);
        this.lblKontakt.TabIndex = 13;
        this.lblKontakt.Text = "Kontakt";
        // 
        // txtKontakt
        // 
        this.txtKontakt.Location = new System.Drawing.Point(150, 286);
        this.txtKontakt.MaxLength = 100;
        this.txtKontakt.Name = "txtKontakt";
        this.txtKontakt.Size = new System.Drawing.Size(340, 23);
        this.txtKontakt.TabIndex = 14;
        // 
        // lblOpis
        // 
        this.lblOpis.AutoSize = true;
        this.lblOpis.Location = new System.Drawing.Point(24, 328);
        this.lblOpis.Name = "lblOpis";
        this.lblOpis.Size = new System.Drawing.Size(32, 15);
        this.lblOpis.TabIndex = 15;
        this.lblOpis.Text = "Opis";
        // 
        // txtOpis
        // 
        this.txtOpis.Location = new System.Drawing.Point(150, 324);
        this.txtOpis.MaxLength = 5000;
        this.txtOpis.Multiline = true;
        this.txtOpis.Name = "txtOpis";
        this.txtOpis.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtOpis.Size = new System.Drawing.Size(340, 126);
        this.txtOpis.TabIndex = 16;
        // 
        // lblGreska
        // 
        this.lblGreska.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this.lblGreska.ForeColor = System.Drawing.Color.Firebrick;
        this.lblGreska.Location = new System.Drawing.Point(24, 458);
        this.lblGreska.Name = "lblGreska";
        this.lblGreska.Size = new System.Drawing.Size(466, 36);
        this.lblGreska.TabIndex = 17;
        this.lblGreska.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnSacuvaj
        // 
        this.btnSacuvaj.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.btnSacuvaj.Location = new System.Drawing.Point(150, 506);
        this.btnSacuvaj.Name = "btnSacuvaj";
        this.btnSacuvaj.Size = new System.Drawing.Size(160, 40);
        this.btnSacuvaj.TabIndex = 18;
        this.btnSacuvaj.Text = "Sačuvaj";
        this.btnSacuvaj.UseVisualStyleBackColor = true;
        this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
        // 
        // btnOtkazi
        // 
        this.btnOtkazi.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnOtkazi.Location = new System.Drawing.Point(330, 506);
        this.btnOtkazi.Name = "btnOtkazi";
        this.btnOtkazi.Size = new System.Drawing.Size(160, 40);
        this.btnOtkazi.TabIndex = 19;
        this.btnOtkazi.Text = "Otkaži";
        this.btnOtkazi.UseVisualStyleBackColor = true;
        // 
        // ItemForm
        // 
        this.AcceptButton = this.btnSacuvaj;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnOtkazi;
        this.ClientSize = new System.Drawing.Size(520, 568);
        this.Controls.Add(this.btnOtkazi);
        this.Controls.Add(this.btnSacuvaj);
        this.Controls.Add(this.lblGreska);
        this.Controls.Add(this.txtOpis);
        this.Controls.Add(this.lblOpis);
        this.Controls.Add(this.txtKontakt);
        this.Controls.Add(this.lblKontakt);
        this.Controls.Add(this.cmbStatus);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.dtpDatum);
        this.Controls.Add(this.lblDatum);
        this.Controls.Add(this.cmbLokacija);
        this.Controls.Add(this.lblLokacija);
        this.Controls.Add(this.cmbKategorija);
        this.Controls.Add(this.lblKategorija);
        this.Controls.Add(this.txtNaziv);
        this.Controls.Add(this.lblNaziv);
        this.Controls.Add(this.cmbTip);
        this.Controls.Add(this.lblTip);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "ItemForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "FindIt - predmet";
        this.Load += new System.EventHandler(this.ItemForm_Load);
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblTip;
    private System.Windows.Forms.ComboBox cmbTip;
    private System.Windows.Forms.Label lblNaziv;
    private System.Windows.Forms.TextBox txtNaziv;
    private System.Windows.Forms.Label lblKategorija;
    private System.Windows.Forms.ComboBox cmbKategorija;
    private System.Windows.Forms.Label lblLokacija;
    private System.Windows.Forms.ComboBox cmbLokacija;
    private System.Windows.Forms.Label lblDatum;
    private System.Windows.Forms.DateTimePicker dtpDatum;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.ComboBox cmbStatus;
    private System.Windows.Forms.Label lblKontakt;
    private System.Windows.Forms.TextBox txtKontakt;
    private System.Windows.Forms.Label lblOpis;
    private System.Windows.Forms.TextBox txtOpis;
    private System.Windows.Forms.Label lblGreska;
    private System.Windows.Forms.Button btnSacuvaj;
    private System.Windows.Forms.Button btnOtkazi;
}
