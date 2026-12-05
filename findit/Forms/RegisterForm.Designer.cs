#nullable disable

namespace FindIt.Forms;

partial class RegisterForm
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
        this.lblIme = new System.Windows.Forms.Label();
        this.txtIme = new System.Windows.Forms.TextBox();
        this.lblPrezime = new System.Windows.Forms.Label();
        this.txtPrezime = new System.Windows.Forms.TextBox();
        this.lblEmail = new System.Windows.Forms.Label();
        this.txtEmail = new System.Windows.Forms.TextBox();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblLozinka = new System.Windows.Forms.Label();
        this.txtLozinka = new System.Windows.Forms.TextBox();
        this.lblPotvrda = new System.Windows.Forms.Label();
        this.txtPotvrda = new System.Windows.Forms.TextBox();
        this.lblGreska = new System.Windows.Forms.Label();
        this.btnSacuvaj = new System.Windows.Forms.Button();
        this.btnOtkazi = new System.Windows.Forms.Button();
        this.SuspendLayout();
        // 
        // lblNaslov
        // 
        this.lblNaslov.AutoSize = true;
        this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
        this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(31, 58, 95);
        this.lblNaslov.Location = new System.Drawing.Point(38, 18);
        this.lblNaslov.Name = "lblNaslov";
        this.lblNaslov.Size = new System.Drawing.Size(146, 32);
        this.lblNaslov.TabIndex = 0;
        this.lblNaslov.Text = "Registracija";
        // 
        // lblIme
        // 
        this.lblIme.AutoSize = true;
        this.lblIme.Location = new System.Drawing.Point(40, 66);
        this.lblIme.Name = "lblIme";
        this.lblIme.Size = new System.Drawing.Size(27, 15);
        this.lblIme.TabIndex = 1;
        this.lblIme.Text = "Ime";
        // 
        // txtIme
        // 
        this.txtIme.Location = new System.Drawing.Point(40, 88);
        this.txtIme.MaxLength = 50;
        this.txtIme.Name = "txtIme";
        this.txtIme.Size = new System.Drawing.Size(200, 23);
        this.txtIme.TabIndex = 2;
        // 
        // lblPrezime
        // 
        this.lblPrezime.AutoSize = true;
        this.lblPrezime.Location = new System.Drawing.Point(270, 66);
        this.lblPrezime.Name = "lblPrezime";
        this.lblPrezime.Size = new System.Drawing.Size(48, 15);
        this.lblPrezime.TabIndex = 3;
        this.lblPrezime.Text = "Prezime";
        // 
        // txtPrezime
        // 
        this.txtPrezime.Location = new System.Drawing.Point(270, 88);
        this.txtPrezime.MaxLength = 50;
        this.txtPrezime.Name = "txtPrezime";
        this.txtPrezime.Size = new System.Drawing.Size(210, 23);
        this.txtPrezime.TabIndex = 4;
        // 
        // lblEmail
        // 
        this.lblEmail.AutoSize = true;
        this.lblEmail.Location = new System.Drawing.Point(40, 130);
        this.lblEmail.Name = "lblEmail";
        this.lblEmail.Size = new System.Drawing.Size(39, 15);
        this.lblEmail.TabIndex = 5;
        this.lblEmail.Text = "Email";
        // 
        // txtEmail
        // 
        this.txtEmail.Location = new System.Drawing.Point(40, 152);
        this.txtEmail.MaxLength = 100;
        this.txtEmail.Name = "txtEmail";
        this.txtEmail.PlaceholderText = "npr. ime@student.rs";
        this.txtEmail.Size = new System.Drawing.Size(440, 23);
        this.txtEmail.TabIndex = 6;
        // 
        // lblTelefon
        // 
        this.lblTelefon.AutoSize = true;
        this.lblTelefon.Location = new System.Drawing.Point(40, 194);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Size = new System.Drawing.Size(66, 15);
        this.lblTelefon.TabIndex = 7;
        this.lblTelefon.Text = "Telefon (opciono)";
        // 
        // txtTelefon
        // 
        this.txtTelefon.Location = new System.Drawing.Point(40, 216);
        this.txtTelefon.MaxLength = 20;
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.Size = new System.Drawing.Size(440, 23);
        this.txtTelefon.TabIndex = 8;
        // 
        // lblLozinka
        // 
        this.lblLozinka.AutoSize = true;
        this.lblLozinka.Location = new System.Drawing.Point(40, 258);
        this.lblLozinka.Name = "lblLozinka";
        this.lblLozinka.Size = new System.Drawing.Size(50, 15);
        this.lblLozinka.TabIndex = 9;
        this.lblLozinka.Text = "Lozinka";
        // 
        // txtLozinka
        // 
        this.txtLozinka.Location = new System.Drawing.Point(40, 280);
        this.txtLozinka.MaxLength = 100;
        this.txtLozinka.Name = "txtLozinka";
        this.txtLozinka.Size = new System.Drawing.Size(210, 23);
        this.txtLozinka.TabIndex = 10;
        this.txtLozinka.UseSystemPasswordChar = true;
        // 
        // lblPotvrda
        // 
        this.lblPotvrda.AutoSize = true;
        this.lblPotvrda.Location = new System.Drawing.Point(270, 258);
        this.lblPotvrda.Name = "lblPotvrda";
        this.lblPotvrda.Size = new System.Drawing.Size(88, 15);
        this.lblPotvrda.TabIndex = 11;
        this.lblPotvrda.Text = "Potvrdi lozinku";
        // 
        // txtPotvrda
        // 
        this.txtPotvrda.Location = new System.Drawing.Point(270, 280);
        this.txtPotvrda.MaxLength = 100;
        this.txtPotvrda.Name = "txtPotvrda";
        this.txtPotvrda.Size = new System.Drawing.Size(210, 23);
        this.txtPotvrda.TabIndex = 12;
        this.txtPotvrda.UseSystemPasswordChar = true;
        // 
        // lblGreska
        // 
        this.lblGreska.Font = new System.Drawing.Font("Segoe UI", 8.75F);
        this.lblGreska.ForeColor = System.Drawing.Color.Firebrick;
        this.lblGreska.Location = new System.Drawing.Point(40, 318);
        this.lblGreska.Name = "lblGreska";
        this.lblGreska.Size = new System.Drawing.Size(440, 36);
        this.lblGreska.TabIndex = 13;
        this.lblGreska.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // btnSacuvaj
        // 
        this.btnSacuvaj.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold);
        this.btnSacuvaj.Location = new System.Drawing.Point(40, 366);
        this.btnSacuvaj.Name = "btnSacuvaj";
        this.btnSacuvaj.Size = new System.Drawing.Size(210, 40);
        this.btnSacuvaj.TabIndex = 14;
        this.btnSacuvaj.Text = "Registruj se";
        this.btnSacuvaj.UseVisualStyleBackColor = true;
        this.btnSacuvaj.Click += new System.EventHandler(this.btnSacuvaj_Click);
        // 
        // btnOtkazi
        // 
        this.btnOtkazi.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnOtkazi.Location = new System.Drawing.Point(270, 366);
        this.btnOtkazi.Name = "btnOtkazi";
        this.btnOtkazi.Size = new System.Drawing.Size(210, 40);
        this.btnOtkazi.TabIndex = 15;
        this.btnOtkazi.Text = "Otkaži";
        this.btnOtkazi.UseVisualStyleBackColor = true;
        // 
        // RegisterForm
        // 
        this.AcceptButton = this.btnSacuvaj;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.White;
        this.CancelButton = this.btnOtkazi;
        this.ClientSize = new System.Drawing.Size(520, 430);
        this.Controls.Add(this.btnOtkazi);
        this.Controls.Add(this.btnSacuvaj);
        this.Controls.Add(this.lblGreska);
        this.Controls.Add(this.txtPotvrda);
        this.Controls.Add(this.lblPotvrda);
        this.Controls.Add(this.txtLozinka);
        this.Controls.Add(this.lblLozinka);
        this.Controls.Add(this.txtTelefon);
        this.Controls.Add(this.lblTelefon);
        this.Controls.Add(this.txtEmail);
        this.Controls.Add(this.lblEmail);
        this.Controls.Add(this.txtPrezime);
        this.Controls.Add(this.lblPrezime);
        this.Controls.Add(this.txtIme);
        this.Controls.Add(this.lblIme);
        this.Controls.Add(this.lblNaslov);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "RegisterForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "FindIt - registracija";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Label lblNaslov;
    private System.Windows.Forms.Label lblIme;
    private System.Windows.Forms.TextBox txtIme;
    private System.Windows.Forms.Label lblPrezime;
    private System.Windows.Forms.TextBox txtPrezime;
    private System.Windows.Forms.Label lblEmail;
    private System.Windows.Forms.TextBox txtEmail;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblLozinka;
    private System.Windows.Forms.TextBox txtLozinka;
    private System.Windows.Forms.Label lblPotvrda;
    private System.Windows.Forms.TextBox txtPotvrda;
    private System.Windows.Forms.Label lblGreska;
    private System.Windows.Forms.Button btnSacuvaj;
    private System.Windows.Forms.Button btnOtkazi;
}
