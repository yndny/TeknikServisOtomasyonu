namespace TeknikServis
{
    partial class frmRolYonetimi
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
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.lstRoller = new System.Windows.Forms.ListBox();
            this.lblRolAdi = new System.Windows.Forms.Label();
            this.txtRolAdi = new System.Windows.Forms.TextBox();
            this.grpYetkiler = new System.Windows.Forms.GroupBox();
            this.chcSistemAyarlari = new System.Windows.Forms.CheckBox();
            this.chcCariIslemler = new System.Windows.Forms.CheckBox();
            this.chcYedekParca = new System.Windows.Forms.CheckBox();
            this.chcKayitTamamlama = new System.Windows.Forms.CheckBox();
            this.chcKayitAcma = new System.Windows.Forms.CheckBox();
            this.chcPersonelSil = new System.Windows.Forms.CheckBox();
            this.chcPersonelEkle = new System.Windows.Forms.CheckBox();
            this.btnYeniRol = new System.Windows.Forms.Button();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.pnlUst.SuspendLayout();
            this.grpYetkiler.SuspendLayout();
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
            this.pnlUst.Size = new System.Drawing.Size(760, 42);
            this.pnlUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(218, 18);
            this.lblBaslik.TabIndex = 1;
            this.lblBaslik.Text = "ROL VE YETKİ YÖNETİMİ";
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
            this.btnKapat.Location = new System.Drawing.Point(715, 0);
            this.btnKapat.Name = "btnKapat";
            this.btnKapat.Size = new System.Drawing.Size(45, 42);
            this.btnKapat.TabIndex = 0;
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.BackColor = System.Drawing.Color.Tomato;
            this.lblListeBaslik.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblListeBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblListeBaslik.Location = new System.Drawing.Point(20, 60);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(240, 28);
            this.lblListeBaslik.TabIndex = 1;
            this.lblListeBaslik.Text = "TANIMLI ROLLER";
            this.lblListeBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstRoller
            // 
            this.lstRoller.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.lstRoller.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstRoller.Font = new System.Drawing.Font("Tahoma", 11F);
            this.lstRoller.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lstRoller.ItemHeight = 20;
            this.lstRoller.Location = new System.Drawing.Point(20, 88);
            this.lstRoller.Name = "lstRoller";
            this.lstRoller.Size = new System.Drawing.Size(240, 280);
            this.lstRoller.TabIndex = 2;
            this.lstRoller.SelectedIndexChanged += new System.EventHandler(this.lstRoller_SelectedIndexChanged);
            // 
            // lblRolAdi
            // 
            this.lblRolAdi.AutoSize = true;
            this.lblRolAdi.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblRolAdi.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblRolAdi.Location = new System.Drawing.Point(290, 65);
            this.lblRolAdi.Name = "lblRolAdi";
            this.lblRolAdi.Size = new System.Drawing.Size(70, 17);
            this.lblRolAdi.TabIndex = 3;
            this.lblRolAdi.Text = "Rol Adı :";
            // 
            // txtRolAdi
            // 
            this.txtRolAdi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtRolAdi.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtRolAdi.Font = new System.Drawing.Font("Tahoma", 11F);
            this.txtRolAdi.ForeColor = System.Drawing.Color.White;
            this.txtRolAdi.Location = new System.Drawing.Point(375, 62);
            this.txtRolAdi.Multiline = true;
            this.txtRolAdi.Name = "txtRolAdi";
            this.txtRolAdi.Size = new System.Drawing.Size(220, 26);
            this.txtRolAdi.TabIndex = 4;
            // 
            // btnYeniRol
            // 
            this.btnYeniRol.BackColor = System.Drawing.Color.DarkCyan;
            this.btnYeniRol.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYeniRol.FlatAppearance.BorderSize = 0;
            this.btnYeniRol.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniRol.Font = new System.Drawing.Font("Tahoma", 9F, System.Drawing.FontStyle.Bold);
            this.btnYeniRol.ForeColor = System.Drawing.Color.White;
            this.btnYeniRol.Location = new System.Drawing.Point(605, 60);
            this.btnYeniRol.Name = "btnYeniRol";
            this.btnYeniRol.Size = new System.Drawing.Size(130, 30);
            this.btnYeniRol.TabIndex = 5;
            this.btnYeniRol.Text = "YENİ ROL";
            this.btnYeniRol.UseVisualStyleBackColor = false;
            this.btnYeniRol.Click += new System.EventHandler(this.btnYeniRol_Click);
            // 
            // grpYetkiler
            // 
            this.grpYetkiler.Controls.Add(this.chcSistemAyarlari);
            this.grpYetkiler.Controls.Add(this.chcCariIslemler);
            this.grpYetkiler.Controls.Add(this.chcYedekParca);
            this.grpYetkiler.Controls.Add(this.chcKayitTamamlama);
            this.grpYetkiler.Controls.Add(this.chcKayitAcma);
            this.grpYetkiler.Controls.Add(this.chcPersonelSil);
            this.grpYetkiler.Controls.Add(this.chcPersonelEkle);
            this.grpYetkiler.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.grpYetkiler.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.grpYetkiler.Location = new System.Drawing.Point(290, 105);
            this.grpYetkiler.Name = "grpYetkiler";
            this.grpYetkiler.Size = new System.Drawing.Size(445, 205);
            this.grpYetkiler.TabIndex = 6;
            this.grpYetkiler.TabStop = false;
            this.grpYetkiler.Text = "Erişim ve Kontrol Yetkileri";
            // 
            // chcPersonelEkle
            // 
            this.chcPersonelEkle.AutoSize = true;
            this.chcPersonelEkle.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcPersonelEkle.Location = new System.Drawing.Point(20, 35);
            this.chcPersonelEkle.Name = "chcPersonelEkle";
            this.chcPersonelEkle.Size = new System.Drawing.Size(123, 20);
            this.chcPersonelEkle.TabIndex = 0;
            this.chcPersonelEkle.Text = "Personel Ekleme";
            this.chcPersonelEkle.UseVisualStyleBackColor = true;
            // 
            // chcPersonelSil
            // 
            this.chcPersonelSil.AutoSize = true;
            this.chcPersonelSil.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcPersonelSil.Location = new System.Drawing.Point(20, 72);
            this.chcPersonelSil.Name = "chcPersonelSil";
            this.chcPersonelSil.Size = new System.Drawing.Size(112, 20);
            this.chcPersonelSil.TabIndex = 1;
            this.chcPersonelSil.Text = "Personel Silme";
            this.chcPersonelSil.UseVisualStyleBackColor = true;
            // 
            // chcKayitAcma
            // 
            this.chcKayitAcma.AutoSize = true;
            this.chcKayitAcma.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcKayitAcma.Location = new System.Drawing.Point(20, 109);
            this.chcKayitAcma.Name = "chcKayitAcma";
            this.chcKayitAcma.Size = new System.Drawing.Size(145, 20);
            this.chcKayitAcma.TabIndex = 2;
            this.chcKayitAcma.Text = "Cihaz / Kayıt Açma";
            this.chcKayitAcma.UseVisualStyleBackColor = true;
            // 
            // chcKayitTamamlama
            // 
            this.chcKayitTamamlama.AutoSize = true;
            this.chcKayitTamamlama.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcKayitTamamlama.Location = new System.Drawing.Point(20, 146);
            this.chcKayitTamamlama.Name = "chcKayitTamamlama";
            this.chcKayitTamamlama.Size = new System.Drawing.Size(166, 20);
            this.chcKayitTamamlama.TabIndex = 3;
            this.chcKayitTamamlama.Text = "Servis / Kayıt Tamamlama";
            this.chcKayitTamamlama.UseVisualStyleBackColor = true;
            // 
            // chcYedekParca
            // 
            this.chcYedekParca.AutoSize = true;
            this.chcYedekParca.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcYedekParca.Location = new System.Drawing.Point(230, 35);
            this.chcYedekParca.Name = "chcYedekParca";
            this.chcYedekParca.Size = new System.Drawing.Size(156, 20);
            this.chcYedekParca.TabIndex = 4;
            this.chcYedekParca.Text = "Yedek Parça / Satış";
            this.chcYedekParca.UseVisualStyleBackColor = true;
            // 
            // chcCariIslemler
            // 
            this.chcCariIslemler.AutoSize = true;
            this.chcCariIslemler.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcCariIslemler.Location = new System.Drawing.Point(230, 72);
            this.chcCariIslemler.Name = "chcCariIslemler";
            this.chcCariIslemler.Size = new System.Drawing.Size(162, 20);
            this.chcCariIslemler.TabIndex = 5;
            this.chcCariIslemler.Text = "Cari / Muhasebe İşl.";
            this.chcCariIslemler.UseVisualStyleBackColor = true;
            // 
            // chcSistemAyarlari
            // 
            this.chcSistemAyarlari.AutoSize = true;
            this.chcSistemAyarlari.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.chcSistemAyarlari.Location = new System.Drawing.Point(230, 109);
            this.chcSistemAyarlari.Name = "chcSistemAyarlari";
            this.chcSistemAyarlari.Size = new System.Drawing.Size(116, 20);
            this.chcSistemAyarlari.TabIndex = 6;
            this.chcSistemAyarlari.Text = "Sistem Ayarları";
            this.chcSistemAyarlari.UseVisualStyleBackColor = true;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(290, 325);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(445, 42);
            this.btnKaydet.TabIndex = 7;
            this.btnKaydet.Text = "ROLÜ KAYDET / GÜNCELLE";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // frmRolYonetimi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(760, 390);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.grpYetkiler);
            this.Controls.Add(this.btnYeniRol);
            this.Controls.Add(this.txtRolAdi);
            this.Controls.Add(this.lblRolAdi);
            this.Controls.Add(this.lstRoller);
            this.Controls.Add(this.lblListeBaslik);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmRolYonetimi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rol ve Yetki Yönetimi";
            this.Load += new System.EventHandler(this.frmRolYonetimi_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.grpYetkiler.ResumeLayout(false);
            this.grpYetkiler.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.ListBox lstRoller;
        private System.Windows.Forms.Label lblRolAdi;
        private System.Windows.Forms.TextBox txtRolAdi;
        private System.Windows.Forms.Button btnYeniRol;
        private System.Windows.Forms.GroupBox grpYetkiler;
        private System.Windows.Forms.CheckBox chcPersonelEkle;
        private System.Windows.Forms.CheckBox chcPersonelSil;
        private System.Windows.Forms.CheckBox chcKayitAcma;
        private System.Windows.Forms.CheckBox chcKayitTamamlama;
        private System.Windows.Forms.CheckBox chcYedekParca;
        private System.Windows.Forms.CheckBox chcCariIslemler;
        private System.Windows.Forms.CheckBox chcSistemAyarlari;
        private System.Windows.Forms.Button btnKaydet;
    }
}