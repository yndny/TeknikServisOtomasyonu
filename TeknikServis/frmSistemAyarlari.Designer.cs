namespace TeknikServis
{
    partial class frmSistemAyarlari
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
            this.grpLimit = new System.Windows.Forms.GroupBox();
            this.chcOtomatikMail = new System.Windows.Forms.CheckBox();
            this.numGunlukLimit = new System.Windows.Forms.NumericUpDown();
            this.lblGunlukLimit = new System.Windows.Forms.Label();
            this.numKritikStok = new System.Windows.Forms.NumericUpDown();
            this.lblKritikStok = new System.Windows.Forms.Label();
            this.grpMail = new System.Windows.Forms.GroupBox();
            this.btnTestMail = new System.Windows.Forms.Button();
            this.txtTestAlici = new System.Windows.Forms.TextBox();
            this.lblTestAlici = new System.Windows.Forms.Label();
            this.chcSSL = new System.Windows.Forms.CheckBox();
            this.txtPort = new System.Windows.Forms.TextBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.txtSmtp = new System.Windows.Forms.TextBox();
            this.lblSmtp = new System.Windows.Forms.Label();
            this.txtMailSifre = new System.Windows.Forms.TextBox();
            this.lblMailSifre = new System.Windows.Forms.Label();
            this.txtGonderenMail = new System.Windows.Forms.TextBox();
            this.lblGonderenMail = new System.Windows.Forms.Label();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.grpLimit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGunlukLimit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKritikStok)).BeginInit();
            this.grpMail.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnKapat);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(720, 42);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(277, 18);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "SİSTEM, LİMİT VE MAİL AYARLARI";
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
            this.btnKapat.Location = new System.Drawing.Point(675, 0);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(45, 42);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // grpLimit
            // 
            this.grpLimit.Controls.Add(this.chcOtomatikMail);
            this.grpLimit.Controls.Add(this.numGunlukLimit);
            this.grpLimit.Controls.Add(this.lblGunlukLimit);
            this.grpLimit.Controls.Add(this.numKritikStok);
            this.grpLimit.Controls.Add(this.lblKritikStok);
            this.grpLimit.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.grpLimit.ForeColor = System.Drawing.Color.Tomato;
            this.grpLimit.Location = new System.Drawing.Point(20, 58);
            this.grpLimit.Name = "grpLimit";
            this.grpLimit.Size = new System.Drawing.Size(310, 260);
            this.grpLimit.TabIndex = 1;
            this.grpLimit.TabStop = false;
            this.grpLimit.Text = "Limit Ayarları";
            // 
            // lblKritikStok
            // 
            this.lblKritikStok.AutoSize = true;
            this.lblKritikStok.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKritikStok.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblKritikStok.Location = new System.Drawing.Point(18, 42);
            this.lblKritikStok.Name = "lblKritikStok";
            this.lblKritikStok.Size = new System.Drawing.Size(150, 16);
            this.lblKritikStok.TabIndex = 0;
            this.lblKritikStok.Text = "Kritik Stok Uyarı Limiti :";
            // 
            // numKritikStok
            // 
            this.numKritikStok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.numKritikStok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numKritikStok.Font = new System.Drawing.Font("Tahoma", 11F);
            this.numKritikStok.ForeColor = System.Drawing.Color.White;
            this.numKritikStok.Location = new System.Drawing.Point(21, 68);
            this.numKritikStok.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numKritikStok.Name = "numKritikStok";
            this.numKritikStok.Size = new System.Drawing.Size(265, 21);
            this.numKritikStok.TabIndex = 1;
            // 
            // lblGunlukLimit
            // 
            this.lblGunlukLimit.AutoSize = true;
            this.lblGunlukLimit.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblGunlukLimit.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblGunlukLimit.Location = new System.Drawing.Point(18, 112);
            this.lblGunlukLimit.Name = "lblGunlukLimit";
            this.lblGunlukLimit.Size = new System.Drawing.Size(161, 16);
            this.lblGunlukLimit.TabIndex = 2;
            this.lblGunlukLimit.Text = "Günlük Arıza Kayıt Limiti :";
            // 
            // numGunlukLimit
            // 
            this.numGunlukLimit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.numGunlukLimit.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numGunlukLimit.Font = new System.Drawing.Font("Tahoma", 11F);
            this.numGunlukLimit.ForeColor = System.Drawing.Color.White;
            this.numGunlukLimit.Location = new System.Drawing.Point(21, 138);
            this.numGunlukLimit.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numGunlukLimit.Name = "numGunlukLimit";
            this.numGunlukLimit.Size = new System.Drawing.Size(265, 21);
            this.numGunlukLimit.TabIndex = 3;
            // 
            // chcOtomatikMail
            // 
            this.chcOtomatikMail.AutoSize = true;
            this.chcOtomatikMail.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcOtomatikMail.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.chcOtomatikMail.Location = new System.Drawing.Point(21, 190);
            this.chcOtomatikMail.Name = "chcOtomatikMail";
            this.chcOtomatikMail.Size = new System.Drawing.Size(230, 20);
            this.chcOtomatikMail.TabIndex = 4;
            this.chcOtomatikMail.Text = "Kayıtta Otomatik Bilgilendirme Maili";
            this.chcOtomatikMail.UseVisualStyleBackColor = true;
            // 
            // grpMail
            // 
            this.grpMail.Controls.Add(this.btnTestMail);
            this.grpMail.Controls.Add(this.txtTestAlici);
            this.grpMail.Controls.Add(this.lblTestAlici);
            this.grpMail.Controls.Add(this.chcSSL);
            this.grpMail.Controls.Add(this.txtPort);
            this.grpMail.Controls.Add(this.lblPort);
            this.grpMail.Controls.Add(this.txtSmtp);
            this.grpMail.Controls.Add(this.lblSmtp);
            this.grpMail.Controls.Add(this.txtMailSifre);
            this.grpMail.Controls.Add(this.lblMailSifre);
            this.grpMail.Controls.Add(this.txtGonderenMail);
            this.grpMail.Controls.Add(this.lblGonderenMail);
            this.grpMail.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.grpMail.ForeColor = System.Drawing.Color.Tomato;
            this.grpMail.Location = new System.Drawing.Point(345, 58);
            this.grpMail.Name = "grpMail";
            this.grpMail.Size = new System.Drawing.Size(355, 260);
            this.grpMail.TabIndex = 2;
            this.grpMail.TabStop = false;
            this.grpMail.Text = "SMTP Mail Ayarları";
            // 
            // lblGonderenMail
            // 
            this.lblGonderenMail.AutoSize = true;
            this.lblGonderenMail.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblGonderenMail.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblGonderenMail.Location = new System.Drawing.Point(15, 34);
            this.lblGonderenMail.Name = "lblGonderenMail";
            this.lblGonderenMail.Size = new System.Drawing.Size(96, 14);
            this.lblGonderenMail.TabIndex = 0;
            this.lblGonderenMail.Text = "Gönderen Mail :";
            // 
            // txtGonderenMail
            // 
            this.txtGonderenMail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtGonderenMail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtGonderenMail.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtGonderenMail.ForeColor = System.Drawing.Color.White;
            this.txtGonderenMail.Location = new System.Drawing.Point(125, 31);
            this.txtGonderenMail.Multiline = true;
            this.txtGonderenMail.Name = "txtGonderenMail";
            this.txtGonderenMail.Size = new System.Drawing.Size(210, 22);
            this.txtGonderenMail.TabIndex = 1;
            // 
            // lblMailSifre
            // 
            this.lblMailSifre.AutoSize = true;
            this.lblMailSifre.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblMailSifre.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblMailSifre.Location = new System.Drawing.Point(15, 68);
            this.lblMailSifre.Name = "lblMailSifre";
            this.lblMailSifre.Size = new System.Drawing.Size(102, 14);
            this.lblMailSifre.TabIndex = 2;
            this.lblMailSifre.Text = "Uygulama Şifresi:";
            // 
            // txtMailSifre
            // 
            this.txtMailSifre.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtMailSifre.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMailSifre.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtMailSifre.ForeColor = System.Drawing.Color.White;
            this.txtMailSifre.Location = new System.Drawing.Point(125, 65);
            this.txtMailSifre.Multiline = true;
            this.txtMailSifre.Name = "txtMailSifre";
            this.txtMailSifre.PasswordChar = '*';
            this.txtMailSifre.Size = new System.Drawing.Size(210, 22);
            this.txtMailSifre.TabIndex = 3;
            // 
            // lblSmtp
            // 
            this.lblSmtp.AutoSize = true;
            this.lblSmtp.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblSmtp.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblSmtp.Location = new System.Drawing.Point(15, 102);
            this.lblSmtp.Name = "lblSmtp";
            this.lblSmtp.Size = new System.Drawing.Size(96, 14);
            this.lblSmtp.TabIndex = 4;
            this.lblSmtp.Text = "SMTP Sunucu :";
            // 
            // txtSmtp
            // 
            this.txtSmtp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtSmtp.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSmtp.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtSmtp.ForeColor = System.Drawing.Color.White;
            this.txtSmtp.Location = new System.Drawing.Point(125, 99);
            this.txtSmtp.Multiline = true;
            this.txtSmtp.Name = "txtSmtp";
            this.txtSmtp.Size = new System.Drawing.Size(210, 22);
            this.txtSmtp.TabIndex = 5;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblPort.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPort.Location = new System.Drawing.Point(15, 136);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(41, 14);
            this.lblPort.TabIndex = 6;
            this.lblPort.Text = "Port :";
            // 
            // txtPort
            // 
            this.txtPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtPort.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPort.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtPort.ForeColor = System.Drawing.Color.White;
            this.txtPort.Location = new System.Drawing.Point(125, 133);
            this.txtPort.Multiline = true;
            this.txtPort.Name = "txtPort";
            this.txtPort.Size = new System.Drawing.Size(90, 22);
            this.txtPort.TabIndex = 7;
            // 
            // chcSSL
            // 
            this.chcSSL.AutoSize = true;
            this.chcSSL.Font = new System.Drawing.Font("Tahoma", 9F);
            this.chcSSL.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.chcSSL.Location = new System.Drawing.Point(235, 134);
            this.chcSSL.Name = "chcSSL";
            this.chcSSL.Size = new System.Drawing.Size(87, 18);
            this.chcSSL.TabIndex = 8;
            this.chcSSL.Text = "SSL Kullan";
            this.chcSSL.UseVisualStyleBackColor = true;
            // 
            // lblTestAlici
            // 
            this.lblTestAlici.AutoSize = true;
            this.lblTestAlici.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.lblTestAlici.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblTestAlici.Location = new System.Drawing.Point(15, 180);
            this.lblTestAlici.Name = "lblTestAlici";
            this.lblTestAlici.Size = new System.Drawing.Size(75, 14);
            this.lblTestAlici.TabIndex = 9;
            this.lblTestAlici.Text = "Test Alıcı :";
            // 
            // txtTestAlici
            // 
            this.txtTestAlici.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtTestAlici.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTestAlici.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtTestAlici.ForeColor = System.Drawing.Color.White;
            this.txtTestAlici.Location = new System.Drawing.Point(125, 177);
            this.txtTestAlici.Multiline = true;
            this.txtTestAlici.Name = "txtTestAlici";
            this.txtTestAlici.Size = new System.Drawing.Size(210, 22);
            this.txtTestAlici.TabIndex = 10;
            // 
            // btnTestMail
            // 
            this.btnTestMail.BackColor = System.Drawing.Color.DarkCyan;
            this.btnTestMail.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestMail.FlatAppearance.BorderSize = 0;
            this.btnTestMail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestMail.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnTestMail.ForeColor = System.Drawing.Color.White;
            this.btnTestMail.Location = new System.Drawing.Point(125, 210);
            this.btnTestMail.Name = "btnTestMail";
            this.btnTestMail.Size = new System.Drawing.Size(210, 32);
            this.btnTestMail.TabIndex = 11;
            this.btnTestMail.Text = "TEST MAİLİ GÖNDER";
            this.btnTestMail.UseVisualStyleBackColor = false;
            this.btnTestMail.Click += new System.EventHandler(this.btnTestMail_Click);
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(20, 332);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(680, 42);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "TÜM AYARLARI KAYDET";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // frmSistemAyarlari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(720, 395);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.grpMail);
            this.Controls.Add(this.grpLimit);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmSistemAyarlari";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistem, Limit ve Mail Ayarları";
            this.Load += new System.EventHandler(this.frmSistemAyarlari_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpLimit.ResumeLayout(false);
            this.grpLimit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGunlukLimit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numKritikStok)).EndInit();
            this.grpMail.ResumeLayout(false);
            this.grpMail.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.GroupBox grpLimit;
        private System.Windows.Forms.Label lblKritikStok;
        private System.Windows.Forms.NumericUpDown numKritikStok;
        private System.Windows.Forms.Label lblGunlukLimit;
        private System.Windows.Forms.NumericUpDown numGunlukLimit;
        private System.Windows.Forms.CheckBox chcOtomatikMail;
        private System.Windows.Forms.GroupBox grpMail;
        private System.Windows.Forms.Label lblGonderenMail;
        private System.Windows.Forms.TextBox txtGonderenMail;
        private System.Windows.Forms.Label lblMailSifre;
        private System.Windows.Forms.TextBox txtMailSifre;
        private System.Windows.Forms.Label lblSmtp;
        private System.Windows.Forms.TextBox txtSmtp;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.CheckBox chcSSL;
        private System.Windows.Forms.Label lblTestAlici;
        private System.Windows.Forms.TextBox txtTestAlici;
        private System.Windows.Forms.Button btnTestMail;
        private System.Windows.Forms.Button btnKaydet;
    }
}