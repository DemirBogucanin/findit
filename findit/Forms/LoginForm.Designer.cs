#nullable disable

namespace FindIt.Forms;

partial class LoginForm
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
        this.lblPodnaslov = new System.Windows.Forms.Label();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblLozinka = new System.Windows.Forms.Label();
        this.txtLozinka = new System.Windows.Forms.TextBox();
        this.lblGreska = new System.Windows.Forms.Label();
        this.btnPrijava = new System.Windows.Forms.Button();
        this.btnRegistracija = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(32, 22);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(112, 45);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "FindIt";
        // 
        // lblPodnaslov
        // 
        this.lblPodnaslov.AutoSize = true;
        this.lblPodnaslov.Font = new System.Drawing.Font("Segoe UI", 9.75F);
        this.lblPodnaslov.ForeColor = System.Drawing.Color.DimGray;
        this.lblPodnaslov.Location = new System.Drawing.Point(36, 72);
        this.lblPodnaslov.Name = "lblPodnaslov";
        this.lblPodnaslov.Size = new System.Drawing.Size(321, 17);
        this.lblPodnaslov.TabIndex = 1;
        this.lblPodnaslov.Text = "Evidencija izgubljenih i pronađenih predmeta";
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(34, 118);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(39, 15);
        this.lblEmail.TabIndex = 2;
        this.lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(34, 140);
        this.txtEmail.MaxLength = 100;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderText = "npr. amar@student.rs";
        this.txtEmail.Size = new System.Drawing.Size(392, 23);
        this.txtEmail.TabIndex = 3;
        // 
        // lblLozinka
        // 
        this.lblLozinka.AutoSize = true;
        this.lblLozinka.Location = new System.Drawing.Point(34, 184);
        this.lblLozinka.Name = "lblLozinka";
        this.lblLozinka.Size = new System.Drawing.Size(50, 15);
        this.lblLozinka.TabIndex = 4;
        this.lblLozinka.Text = "Lozinka";
        // 
        // txtLozinka
        // 
        this.txtLozinka.Location = new System.Drawing.Point(34, 206);
        this.txtLozinka.MaxLength = 100;
        this.txtLozinka.Name = "txtLozinka";
        this.txtLozinka.PlaceholderText = "Unesite lozinku";
        this.txtLozinka.Size = new System.Drawing.Size(392, 23);
        this.txtLozinka.TabIndex = 5;
        this.txtLozinka.UseSystemPasswordChar = true;
        // 
        // lblGreska
        // 
        this.lblGreska.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this.lblGreska.ForeColor = System.Drawing.Color.Firebrick;
        this.lblGreska.Location = new System.Drawing.Point(34, 240);
        this.lblGreska.Name = "lblGreska";
        this.lblGreska.Size = new System.Drawing.Size(392, 38);
        this.lblGreska.TabIndex = 6;
        this.lblGreska.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnPrijava
        // 
        this.btnPrijava.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        this.btnPrijava.Location = new System.Drawing.Point(34, 286);
        this.btnPrijava.Name = "btnPrijava";
        this.btnPrijava.Size = new System.Drawing.Size(392, 42);
        this.btnPrijava.TabIndex = 7;
        this.btnPrijava.Text = "Prijavi se";
        this.btnPrijava.UseVisualStyleBackColor = true;
        this.btnPrijava.Click += new System.EventHandler(this.btnPrijava_Click);
        // 
        // btnRegistracija
        // 
        this.btnRegistracija.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRegistracija.FlatAppearance.BorderSize = 0;
        this.btnRegistracija.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRegistracija.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.btnRegistracija.Location = new System.Drawing.Point(34, 338);
        this.btnRegistracija.Name = "btnRegistracija";
        this.btnRegistracija.Size = new System.Drawing.Size(392, 30);
        this.btnRegistracija.TabIndex = 8;
        this.btnRegistracija.Text = "Nemaš nalog? Registruj se";
        this.btnRegistracija.UseVisualStyleBackColor = true;
        this.btnRegistracija.Click += new System.EventHandler(this.btnRegistracija_Click);
        // 
        // LoginForm
        // 
        this.AcceptButton = this.btnPrijava;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.ClientSize = new System.Drawing.Size(460, 392);
        this.Controls.Add(this.btnRegistracija);
        this.Controls.Add(this.btnPrijava);
        this.Controls.Add(this.lblGreska);
        this.Controls.Add(this.txtLozinka);
        this.Controls.Add(this.lblLozinka);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.lblPodnaslov);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        this.Name = "LoginForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "FindIt - prijava";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblPodnaslov;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblLozinka;
    private System.Windows.Forms.TextBox txtLozinka;
    private System.Windows.Forms.Label lblGreska;
    private System.Windows.Forms.Button btnPrijava;
    private System.Windows.Forms.Button btnRegistracija;
}
