namespace TeknikServis
{
    partial class frmKullaniciProfil
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlKart = new System.Windows.Forms.Panel();
            this.btnFotoDegistir = new System.Windows.Forms.Button();
            this.lblKartMeslek = new System.Windows.Forms.Label();
            this.lblKartAdSoyad = new System.Windows.Forms.Label();
            this.picProfil = new System.Windows.Forms.PictureBox();
            this.lblPersonelID = new System.Windows.Forms.Label();
            this.txtPersonelID = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblGorev = new System.Windows.Forms.Label();
            this.txtGorev = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.MaskedTextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtEposta = new System.Windows.Forms.TextBox();
            this.lblAdres = new System.Windows.Forms.Label();
            this.txtAdres = new System.Windows.Forms.TextBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            this.btnYeniPersonelFormAc = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.pnlKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfil)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnKapat);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(520, 42);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.Tomato;
            this.lblBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(156, 18);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "KULLANICI PROFİLİ";
            // 
            // btnKapat
            // 
            this.btnKapat.BackColor = System.Drawing.Color.Firebrick;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(475, 0);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(45, 42);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // pnlKart
            // 
            this.pnlKart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.pnlKart.Controls.Add(this.btnFotoDegistir);
            this.pnlKart.Controls.Add(this.lblKartMeslek);
            this.pnlKart.Controls.Add(this.lblKartAdSoyad);
            this.pnlKart.Controls.Add(this.picProfil);
            this.pnlKart.Location = new System.Drawing.Point(25, 58);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(470, 115);
            this.pnlKart.TabIndex = 1;
            // 
            // picProfil
            // 
            this.picProfil.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.picProfil.Location = new System.Drawing.Point(15, 12);
            this.picProfil.Name = "picProfil";
            this.picProfil.Size = new System.Drawing.Size(90, 90);
            this.picProfil.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProfil.TabIndex = 0;
            this.picProfil.TabStop = false;
            // 
            // lblKartAdSoyad
            // 
            this.lblKartAdSoyad.AutoSize = true;
            this.lblKartAdSoyad.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartAdSoyad.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblKartAdSoyad.Location = new System.Drawing.Point(120, 20);
            this.lblKartAdSoyad.Name = "lblKartAdSoyad";
            this.lblKartAdSoyad.Size = new System.Drawing.Size(156, 21);
            this.lblKartAdSoyad.TabIndex = 1;
            this.lblKartAdSoyad.Text = "Sistem Yöneticisi";
            // 
            // lblKartMeslek
            // 
            this.lblKartMeslek.AutoSize = true;
            this.lblKartMeslek.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblKartMeslek.ForeColor = System.Drawing.Color.Tomato;
            this.lblKartMeslek.Location = new System.Drawing.Point(122, 48);
            this.lblKartMeslek.Name = "lblKartMeslek";
            this.lblKartMeslek.Size = new System.Drawing.Size(78, 17);
            this.lblKartMeslek.TabIndex = 2;
            this.lblKartMeslek.Text = "YÖNETİCİ";
            // 
            // btnFotoDegistir
            // 
            this.btnFotoDegistir.BackColor = System.Drawing.Color.DarkCyan;
            this.btnFotoDegistir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFotoDegistir.FlatAppearance.BorderSize = 0;
            this.btnFotoDegistir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFotoDegistir.Font = new System.Drawing.Font("Tahoma", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnFotoDegistir.ForeColor = System.Drawing.Color.White;
            this.btnFotoDegistir.Location = new System.Drawing.Point(123, 76);
            this.btnFotoDegistir.Name = "btnFotoDegistir";
            this.btnFotoDegistir.Size = new System.Drawing.Size(135, 26);
            this.btnFotoDegistir.TabIndex = 3;
            this.btnFotoDegistir.Text = "Fotoğraf Seç";
            this.btnFotoDegistir.UseVisualStyleBackColor = false;
            this.btnFotoDegistir.Click += new System.EventHandler(this.btnFotoDegistir_Click);
            // 
            // lblPersonelID
            // 
            this.lblPersonelID.AutoSize = true;
            this.lblPersonelID.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPersonelID.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPersonelID.Location = new System.Drawing.Point(25, 195);
            this.lblPersonelID.Name = "lblPersonelID";
            this.lblPersonelID.Size = new System.Drawing.Size(93, 16);
            this.lblPersonelID.TabIndex = 2;
            this.lblPersonelID.Text = "Personel ID :";
            // 
            // txtPersonelID
            // 
            this.txtPersonelID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.txtPersonelID.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPersonelID.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.txtPersonelID.ForeColor = System.Drawing.Color.Tomato;
            this.txtPersonelID.Location = new System.Drawing.Point(175, 192);
            this.txtPersonelID.Multiline = true;
            this.txtPersonelID.Name = "txtPersonelID";
            this.txtPersonelID.ReadOnly = true;
            this.txtPersonelID.Size = new System.Drawing.Size(320, 25);
            this.txtPersonelID.TabIndex = 3;
            // 
            // lblAdSoyad
            // 
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdSoyad.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAdSoyad.Location = new System.Drawing.Point(25, 233);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Size = new System.Drawing.Size(75, 16);
            this.lblAdSoyad.TabIndex = 4;
            this.lblAdSoyad.Text = "Ad Soyad :";
            // 
            // txtAdSoyad
            // 
            this.txtAdSoyad.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdSoyad.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.txtAdSoyad.ForeColor = System.Drawing.Color.Silver;
            this.txtAdSoyad.Location = new System.Drawing.Point(175, 230);
            this.txtAdSoyad.Multiline = true;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.ReadOnly = true;
            this.txtAdSoyad.Size = new System.Drawing.Size(320, 25);
            this.txtAdSoyad.TabIndex = 5;
            // 
            // lblGorev
            // 
            this.lblGorev.AutoSize = true;
            this.lblGorev.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGorev.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblGorev.Location = new System.Drawing.Point(25, 271);
            this.lblGorev.Name = "lblGorev";
            this.lblGorev.Size = new System.Drawing.Size(122, 16);
            this.lblGorev.TabIndex = 6;
            this.lblGorev.Text = "Görev / Pozisyon :";
            // 
            // txtGorev
            // 
            this.txtGorev.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.txtGorev.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGorev.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.txtGorev.ForeColor = System.Drawing.Color.Silver;
            this.txtGorev.Location = new System.Drawing.Point(175, 268);
            this.txtGorev.Multiline = true;
            this.txtGorev.Name = "txtGorev";
            this.txtGorev.ReadOnly = true;
            this.txtGorev.Size = new System.Drawing.Size(320, 25);
            this.txtGorev.TabIndex = 7;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTelefon.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblTelefon.Location = new System.Drawing.Point(25, 309);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(63, 16);
            this.lblTelefon.TabIndex = 8;
            this.lblTelefon.Text = "Telefon :";
            // 
            // txtTelefon
            // 
            this.txtTelefon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtTelefon.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTelefon.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtTelefon.ForeColor = System.Drawing.Color.White;
            this.txtTelefon.Location = new System.Drawing.Point(175, 306);
            this.txtTelefon.Mask = "(999) 000-0000";
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(320, 22);
            this.txtTelefon.TabIndex = 9;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblEposta.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblEposta.Location = new System.Drawing.Point(25, 347);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(63, 16);
            this.lblEposta.TabIndex = 10;
            this.lblEposta.Text = "E-Posta :";
            // 
            // txtEposta
            // 
            this.txtEposta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtEposta.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEposta.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.txtEposta.ForeColor = System.Drawing.Color.White;
            this.txtEposta.Location = new System.Drawing.Point(175, 344);
            this.txtEposta.Multiline = true;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.Size = new System.Drawing.Size(320, 25);
            this.txtEposta.TabIndex = 11;
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAdres.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAdres.Location = new System.Drawing.Point(25, 385);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(52, 16);
            this.lblAdres.TabIndex = 12;
            this.lblAdres.Text = "Adres :";
            // 
            // txtAdres
            // 
            this.txtAdres.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtAdres.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAdres.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtAdres.ForeColor = System.Drawing.Color.White;
            this.txtAdres.Location = new System.Drawing.Point(175, 382);
            this.txtAdres.MaxLength = 255;
            this.txtAdres.Multiline = true;
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(320, 75);
            this.txtAdres.TabIndex = 13;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(25, 475);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(225, 40);
            this.btnGuncelle.TabIndex = 14;
            this.btnGuncelle.Text = "BİLGİLERİ GÜNCELLE";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnYeniPersonelFormAc
            // 
            this.btnYeniPersonelFormAc.BackColor = System.Drawing.Color.Tomato;
            this.btnYeniPersonelFormAc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniPersonelFormAc.FlatAppearance.BorderSize = 0;
            this.btnYeniPersonelFormAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniPersonelFormAc.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnYeniPersonelFormAc.ForeColor = System.Drawing.Color.White;
            this.btnYeniPersonelFormAc.Location = new System.Drawing.Point(270, 475);
            this.btnYeniPersonelFormAc.Name = "btnYeniPersonelFormAc";
            this.btnYeniPersonelFormAc.Size = new System.Drawing.Size(225, 40);
            this.btnYeniPersonelFormAc.TabIndex = 15;
            this.btnYeniPersonelFormAc.Text = "YENİ PERSONEL EKLE";
            this.btnYeniPersonelFormAc.UseVisualStyleBackColor = false;
            this.btnYeniPersonelFormAc.Click += new System.EventHandler(this.btnYeniPersonelFormAc_Click);
            // 
            // frmKullaniciProfil
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(520, 535);
            this.Controls.Add(this.btnYeniPersonelFormAc);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.txtEposta);
            this.Controls.Add(this.lblEposta);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtGorev);
            this.Controls.Add(this.lblGorev);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.txtPersonelID);
            this.Controls.Add(this.lblPersonelID);
            this.Controls.Add(this.pnlKart);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmKullaniciProfil";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kullanıcı Profili";
            this.Load += new System.EventHandler(this.frmKullaniciProfil_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picProfil)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.PictureBox picProfil;
        private System.Windows.Forms.Label lblKartAdSoyad;
        private System.Windows.Forms.Label lblKartMeslek;
        private System.Windows.Forms.Button btnFotoDegistir;
        private System.Windows.Forms.Label lblPersonelID;
        private System.Windows.Forms.TextBox txtPersonelID;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblGorev;
        private System.Windows.Forms.TextBox txtGorev;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.MaskedTextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private System.Windows.Forms.TextBox txtEposta;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        private System.Windows.Forms.Button btnGuncelle;
        private System.Windows.Forms.Button btnYeniPersonelFormAc;
    }
}