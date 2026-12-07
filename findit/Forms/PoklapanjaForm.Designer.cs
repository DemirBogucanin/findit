#nullable disable

namespace FindIt.Forms;

partial class PoklapanjaForm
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
        this.lblInfo = new System.Windows.Forms.Label();
        this.dgvPoklapanja = new System.Windows.Forms.DataGridView();
        this.lblPoruka = new System.Windows.Forms.Label();
        this.btnPotvrdi = new System.Windows.Forms.Button();
        this.btnOdbij = new System.Windows.Forms.Button();
        this.btnZatvori = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPoklapanja)).BeginInit();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(20, 15);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(211, 30);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "Predložena poklapanja";
        // 
        // lblInfo
        // 
        this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
        this.lblInfo.Location = new System.Drawing.Point(22, 52);
        this.lblInfo.Name = "lblInfo";
        this.lblInfo.Size = new System.Drawing.Size(856, 22);
        this.lblInfo.TabIndex = 1;
        // 
        // dgvPoklapanja
        // 
        this.dgvPoklapanja.AllowUserToAddRows = false;
        this.dgvPoklapanja.AllowUserToDeleteRows = false;
        this.dgvPoklapanja.AllowUserToResizeRows = false;
        this.dgvPoklapanja.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
        this.dgvPoklapanja.BackgroundColor = System.Drawing.Color.White;
        this.dgvPoklapanja.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.dgvPoklapanja.ColumnHeadersHeight = 34;
        this.dgvPoklapanja.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        this.dgvPoklapanja.Location = new System.Drawing.Point(20, 82);
        this.dgvPoklapanja.MultiSelect = false;
        this.dgvPoklapanja.Name = "dgvPoklapanja";
        this.dgvPoklapanja.ReadOnly = true;
        this.dgvPoklapanja.RowHeadersVisible = false;
        this.dgvPoklapanja.RowTemplate.Height = 30;
        this.dgvPoklapanja.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPoklapanja.Size = new System.Drawing.Size(860, 330);
        this.dgvPoklapanja.TabIndex = 2;
        this.dgvPoklapanja.SelectionChanged += new System.EventHandler(this.dgvPoklapanja_SelectionChanged);
        // 
        // lblPoruka
        // 
        this.lblPoruka.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
        this.lblPoruka.ForeColor = System.Drawing.Color.DimGray;
        this.lblPoruka.Location = new System.Drawing.Point(20, 425);
        this.lblPoruka.Name = "lblPoruka";
        this.lblPoruka.Size = new System.Drawing.Size(500, 38);
        this.lblPoruka.TabIndex = 3;
        // 
        // btnPotvrdi
        // 
        this.btnPotvrdi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnPotvrdi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.btnPotvrdi.Location = new System.Drawing.Point(540, 430);
        this.btnPotvrdi.Name = "btnPotvrdi";
        this.btnPotvrdi.Size = new System.Drawing.Size(110, 36);
        this.btnPotvrdi.TabIndex = 4;
        this.btnPotvrdi.Text = "Potvrdi";
        this.btnPotvrdi.UseVisualStyleBackColor = true;
        this.btnPotvrdi.Click += new System.EventHandler(this.btnPotvrdi_Click);
        // 
        // btnOdbij
        // 
        this.btnOdbij.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnOdbij.Location = new System.Drawing.Point(660, 430);
        this.btnOdbij.Name = "btnOdbij";
        this.btnOdbij.Size = new System.Drawing.Size(100, 36);
        this.btnOdbij.TabIndex = 5;
        this.btnOdbij.Text = "Odbij";
        this.btnOdbij.UseVisualStyleBackColor = true;
        this.btnOdbij.Click += new System.EventHandler(this.btnOdbij_Click);
        // 
        // btnZatvori
        // 
        this.btnZatvori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
        this.btnZatvori.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnZatvori.Location = new System.Drawing.Point(770, 430);
        this.btnZatvori.Name = "btnZatvori";
        this.btnZatvori.Size = new System.Drawing.Size(110, 36);
        this.btnZatvori.TabIndex = 6;
        this.btnZatvori.Text = "Zatvori";
        this.btnZatvori.UseVisualStyleBackColor = true;
        // 
        // PoklapanjaForm
        // 
        this.AcceptButton = this.btnPotvrdi;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnZatvori;
        this.ClientSize = new System.Drawing.Size(900, 490);
        this.Controls.Add(this.btnZatvori);
        this.Controls.Add(this.btnOdbij);
        this.Controls.Add(this.btnPotvrdi);
        this.Controls.Add(this.lblPoruka);
        this.Controls.Add(this.dgvPoklapanja);
        this.Controls.Add(this.lblInfo);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(760, 430);
        this.Name = "PoklapanjaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "FindIt - poklapanja";
        this.Load += new System.EventHandler(this.PoklapanjaForm_Load);
        ((System.ComponentModel.ISupportInitialize)(this.dgvPoklapanja)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblInfo;
    private System.Windows.Forms.DataGridView dgvPoklapanja;
    private System.Windows.Forms.Label lblPoruka;
    private System.Windows.Forms.Button btnPotvrdi;
    private System.Windows.Forms.Button btnOdbij;
    private System.Windows.Forms.Button btnZatvori;
}
