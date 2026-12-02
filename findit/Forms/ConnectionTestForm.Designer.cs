#nullable disable

namespace FindIt.Forms;

partial class ConnectionTestForm
{
    /// <summary>
    /// Potrebno za Windows Forms designer.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Oslobađa resurse koje koristi forma.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Metoda koju designer koristi za inicijalizaciju kontrole.
    /// </summary>
    private void InitializeComponent()
    {
        this.lblNaslov = new System.Windows.Forms.Label();
        this.lblPodnaslov = new System.Windows.Forms.Label();
        this.grpKonekcija = new System.Windows.Forms.GroupBox();
        this.lblServerCaption = new System.Windows.Forms.Label();
        this.lblServerValue = new System.Windows.Forms.Label();
        this.lblBazaCaption = new System.Windows.Forms.Label();
        this.lblBazaValue = new System.Windows.Forms.Label();
        this.lblStatus = new System.Windows.Forms.Label();
        this.btnTest = new System.Windows.Forms.Button();
        this.lblNapomena = new System.Windows.Forms.Label();
        this.grpKonekcija.SuspendLayout();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(28, 18);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(105, 41);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "FindIt";
        // 
        // lblPodnaslov
        // 
        this.lblPodnaslov.AutoSize = true;
        this.lblPodnaslov.Font = new System.Drawing.Font("Segoe UI", 10F);
        this.lblPodnaslov.ForeColor = System.Drawing.Color.DimGray;
        this.lblPodnaslov.Location = new System.Drawing.Point(31, 66);
        this.lblPodnaslov.Name = "lblPodnaslov";
        this.lblPodnaslov.Size = new System.Drawing.Size(273, 19);
        this.lblPodnaslov.TabIndex = 1;
        this.lblPodnaslov.Text = "Provjera konekcije sa MySQL bazom podataka";
        // 
        // grpKonekcija
        // 
        this.grpKonekcija.Controls.Add(this.lblServerCaption);
        this.grpKonekcija.Controls.Add(this.lblServerValue);
        this.grpKonekcija.Controls.Add(this.lblBazaCaption);
        this.grpKonekcija.Controls.Add(this.lblBazaValue);
        this.grpKonekcija.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.grpKonekcija.Location = new System.Drawing.Point(28, 100);
        this.grpKonekcija.Name = "grpKonekcija";
        this.grpKonekcija.Size = new System.Drawing.Size(500, 100);
        this.grpKonekcija.TabIndex = 2;
        this.grpKonekcija.TabStop = false;
        this.grpKonekcija.Text = "Parametri konekcije";
        // 
        // lblServerCaption
        // 
        this.lblServerCaption.AutoSize = true;
        this.lblServerCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblServerCaption.Location = new System.Drawing.Point(16, 30);
        this.lblServerCaption.Name = "lblServerCaption";
        this.lblServerCaption.Size = new System.Drawing.Size(45, 15);
        this.lblServerCaption.TabIndex = 0;
        this.lblServerCaption.Text = "Server:";
        // 
        // lblServerValue
        // 
        this.lblServerValue.AutoSize = true;
        this.lblServerValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblServerValue.Location = new System.Drawing.Point(85, 30);
        this.lblServerValue.Name = "lblServerValue";
        this.lblServerValue.Size = new System.Drawing.Size(16, 15);
        this.lblServerValue.TabIndex = 1;
        this.lblServerValue.Text = "-";
        // 
        // lblBazaCaption
        // 
        this.lblBazaCaption.AutoSize = true;
        this.lblBazaCaption.ForeColor = System.Drawing.Color.DimGray;
        this.lblBazaCaption.Location = new System.Drawing.Point(16, 62);
        this.lblBazaCaption.Name = "lblBazaCaption";
        this.lblBazaCaption.Size = new System.Drawing.Size(37, 15);
        this.lblBazaCaption.TabIndex = 2;
        this.lblBazaCaption.Text = "Baza:";
        // 
        // lblBazaValue
        // 
        this.lblBazaValue.AutoSize = true;
        this.lblBazaValue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblBazaValue.Location = new System.Drawing.Point(85, 62);
        this.lblBazaValue.Name = "lblBazaValue";
        this.lblBazaValue.Size = new System.Drawing.Size(16, 15);
        this.lblBazaValue.TabIndex = 3;
        this.lblBazaValue.Text = "-";
        // 
        // lblStatus
        // 
        this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
        this.lblStatus.Location = new System.Drawing.Point(31, 218);
        this.lblStatus.Name = "lblStatus";
        this.lblStatus.Size = new System.Drawing.Size(497, 25);
        this.lblStatus.TabIndex = 3;
        this.lblStatus.Text = "Provjeravam konekciju...";
        this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnTest
        // 
        this.btnTest.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.btnTest.Location = new System.Drawing.Point(28, 260);
        this.btnTest.Name = "btnTest";
        this.btnTest.Size = new System.Drawing.Size(180, 38);
        this.btnTest.TabIndex = 4;
        this.btnTest.Text = "Testiraj konekciju";
        this.btnTest.UseVisualStyleBackColor = true;
        this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
        // 
        // lblNapomena
        // 
        this.lblNapomena.AutoSize = true;
        this.lblNapomena.Font = new System.Drawing.Font("Segoe UI", 8.25F);
        this.lblNapomena.ForeColor = System.Drawing.Color.Gray;
        this.lblNapomena.Location = new System.Drawing.Point(228, 273);
        this.lblNapomena.Name = "lblNapomena";
        this.lblNapomena.Size = new System.Drawing.Size(154, 13);
        this.lblNapomena.TabIndex = 5;
        this.lblNapomena.Text = "Korak 2 - privremena forma";
        // 
        // ConnectionTestForm
        // 
        this.AcceptButton = this.btnTest;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(556, 330);
        this.Controls.Add(this.lblNapomena);
        this.Controls.Add(this.btnTest);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.grpKonekcija);
        this.Controls.Add(this.lblPodnaslov);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "ConnectionTestForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FindIt - provjera konekcije";
        this.Load += new System.EventHandler(this.ConnectionTestForm_Load);
        this.grpKonekcija.ResumeLayout(false);
        this.grpKonekcija.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblPodnaslov;
    private System.Windows.Forms.GroupBox grpKonekcija;
    private System.Windows.Forms.Label lblServerCaption;
    private System.Windows.Forms.Label lblServerValue;
    private System.Windows.Forms.Label lblBazaCaption;
    private System.Windows.Forms.Label lblBazaValue;
    private System.Windows.Forms.Label lblStatus;
    private System.Windows.Forms.Button btnTest;
    private System.Windows.Forms.Label lblNapomena;
}
