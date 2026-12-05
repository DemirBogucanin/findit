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
        this.btnOsvjezi = new System.Windows.Forms.Button();
        this.lblPoruka = new System.Windows.Forms.Label();
        this.dgvPredmeti = new System.Windows.Forms.DataGridView();
        this.lblUkupno = new System.Windows.Forms.Label();
        this.lblPomoc = new System.Windows.Forms.Label();
        this.pnlTop.SuspendLayout();
        this.pnlAkcije.SuspendLayout();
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
        this.pnlAkcije.Controls.Add(this.btnOsvjezi);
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
        this.btnNovi.Size = new System.Drawing.Size(110, 34);
        this.btnNovi.TabIndex = 0;
        this.btnNovi.Text = "Novi predmet";
        this.btnNovi.UseVisualStyleBackColor = true;
        this.btnNovi.Click += new System.EventHandler(this.btnNovi_Click);
        // 
        // btnIzmeni
        // 
        this.btnIzmeni.Location = new System.Drawing.Point(140, 10);
        this.btnIzmeni.Name = "btnIzmeni";
        this.btnIzmeni.Size = new System.Drawing.Size(110, 34);
        this.btnIzmeni.TabIndex = 1;
        this.btnIzmeni.Text = "Izmeni";
        this.btnIzmeni.UseVisualStyleBackColor = true;
        this.btnIzmeni.Click += new System.EventHandler(this.btnIzmeni_Click);
        // 
        // btnObrisi
        // 
        this.btnObrisi.Location = new System.Drawing.Point(260, 10);
        this.btnObrisi.Name = "btnObrisi";
        this.btnObrisi.Size = new System.Drawing.Size(110, 34);
        this.btnObrisi.TabIndex = 2;
        this.btnObrisi.Text = "Obriši";
        this.btnObrisi.UseVisualStyleBackColor = true;
        this.btnObrisi.Click += new System.EventHandler(this.btnObrisi_Click);
        // 
        // btnOsvjezi
        // 
        this.btnOsvjezi.Location = new System.Drawing.Point(380, 10);
        this.btnOsvjezi.Name = "btnOsvjezi";
        this.btnOsvjezi.Size = new System.Drawing.Size(110, 34);
        this.btnOsvjezi.TabIndex = 3;
        this.btnOsvjezi.Text = "Osvježi";
        this.btnOsvjezi.UseVisualStyleBackColor = true;
        this.btnOsvjezi.Click += new System.EventHandler(this.btnOsvjezi_Click);
        // 
        // lblPoruka
        // 
        this.lblPoruka.AutoSize = true;
        this.lblPoruka.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoruka.Location = new System.Drawing.Point(510, 19);
        this.lblPoruka.Name = "lblPoruka";
        this.lblPoruka.Size = new System.Drawing.Size(0, 15);
        this.lblPoruka.TabIndex = 4;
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
        this.dgvPredmeti.Location = new System.Drawing.Point(20, 132);
        this.dgvPredmeti.MultiSelect = false;
        this.dgvPredmeti.Name = "dgvPredmeti";
        this.dgvPredmeti.ReadOnly = true;
        this.dgvPredmeti.RowHeadersVisible = false;
        this.dgvPredmeti.RowTemplate.Height = 30;
        this.dgvPredmeti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPredmeti.Size = new System.Drawing.Size(1080, 470);
        this.dgvPredmeti.TabIndex = 2;
        this.dgvPredmeti.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPredmeti_CellDoubleClick);
        this.dgvPredmeti.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvPredmeti_CellFormatting);
        this.dgvPredmeti.SelectionChanged += new System.EventHandler(this.dgvPredmeti_SelectionChanged);
        // 
        // lblUkupno
        // 
        this.lblUkupno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblUkupno.AutoSize = true;
        this.lblUkupno.ForeColor = System.Drawing.Color.DimGray;
        this.lblUkupno.Location = new System.Drawing.Point(20, 614);
        this.lblUkupno.Name = "lblUkupno";
        this.lblUkupno.Size = new System.Drawing.Size(0, 15);
        this.lblUkupno.TabIndex = 3;
        // 
        // lblPomoc
        // 
        this.lblPomoc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.lblPomoc.ForeColor = System.Drawing.Color.Gray;
        this.lblPomoc.Location = new System.Drawing.Point(820, 614);
        this.lblPomoc.Name = "lblPomoc";
        this.lblPomoc.Size = new System.Drawing.Size(280, 15);
        this.lblPomoc.TabIndex = 4;
        this.lblPomoc.Text = "Dvoklik na red otvara izmenu";
        this.lblPomoc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
        // 
        // MainForm
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(244, 246, 249);
        this.ClientSize = new System.Drawing.Size(1120, 650);
        this.Controls.Add(this.lblPomoc);
        this.Controls.Add(this.lblUkupno);
        this.Controls.Add(this.dgvPredmeti);
        this.Controls.Add(this.pnlAkcije);
        this.Controls.Add(this.pnlTop);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(900, 500);
        this.Name = "MainForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FindIt";
        this.Load += new System.EventHandler(this.MainForm_Load);
        this.pnlTop.ResumeLayout(false);
        this.pnlTop.PerformLayout();
        this.pnlAkcije.ResumeLayout(false);
        this.pnlAkcije.PerformLayout();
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
    private System.Windows.Forms.Button btnOsvjezi;
    private System.Windows.Forms.Label lblPoruka;
    private System.Windows.Forms.DataGridView dgvPredmeti;
    private System.Windows.Forms.Label lblUkupno;
    private System.Windows.Forms.Label lblPomoc;
}
