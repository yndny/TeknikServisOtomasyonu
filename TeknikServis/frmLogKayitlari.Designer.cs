namespace TeknikServis
{
    partial class frmLogKayitlari
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.dgvLog = new System.Windows.Forms.DataGridView();
            this.btnLogFiltrele = new System.Windows.Forms.Button();
            this.txtLogAra = new System.Windows.Forms.TextBox();
            this.cmbIslemTuru = new System.Windows.Forms.ComboBox();
            this.dtpLogBitis = new System.Windows.Forms.DateTimePicker();
            this.dtpLogBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblLogAra = new System.Windows.Forms.Label();
            this.lblLogTarih = new System.Windows.Forms.Label();
            this.tabStok = new System.Windows.Forms.TabPage();
            this.dgvStok = new System.Windows.Forms.DataGridView();
            this.btnStokFiltrele = new System.Windows.Forms.Button();
            this.txtStokAra = new System.Windows.Forms.TextBox();
            this.dtpStokBitis = new System.Windows.Forms.DateTimePicker();
            this.dtpStokBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblStokAra = new System.Windows.Forms.Label();
            this.lblStokTarih = new System.Windows.Forms.Label();
            this.pnlUst.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).BeginInit();
            this.tabStok.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStok)).BeginInit();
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
            this.pnlUst.Size = new System.Drawing.Size(950, 42);
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblBaslik.Text = "ADMİN - LOG KAYITLARI VE STOK HAREKETLERİ";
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
            this.btnKapat.Location = new System.Drawing.Point(905, 0);
            this.btnKapat.Size = new System.Drawing.Size(45, 42);
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabLog);
            this.tabControl1.Controls.Add(this.tabStok);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(0, 42);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(950, 488);
            // 
            // tabLog
            // 
            this.tabLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.tabLog.Controls.Add(this.dgvLog);
            this.tabLog.Controls.Add(this.btnLogFiltrele);
            this.tabLog.Controls.Add(this.txtLogAra);
            this.tabLog.Controls.Add(this.cmbIslemTuru);
            this.tabLog.Controls.Add(this.dtpLogBitis);
            this.tabLog.Controls.Add(this.dtpLogBaslangic);
            this.tabLog.Controls.Add(this.lblLogAra);
            this.tabLog.Controls.Add(this.lblLogTarih);
            this.tabLog.Text = "Sistem Log Kayıtları";
            // 
            // lblLogTarih
            // 
            this.lblLogTarih.AutoSize = true;
            this.lblLogTarih.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblLogTarih.Location = new System.Drawing.Point(15, 18);
            this.lblLogTarih.Text = "Tarih Aralığı :";
            // 
            // dtpLogBaslangic
            // 
            this.dtpLogBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLogBaslangic.Location = new System.Drawing.Point(115, 14);
            this.dtpLogBaslangic.Size = new System.Drawing.Size(110, 23);
            // 
            // dtpLogBitis
            // 
            this.dtpLogBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpLogBitis.Location = new System.Drawing.Point(235, 14);
            this.dtpLogBitis.Size = new System.Drawing.Size(110, 23);
            // 
            // cmbIslemTuru
            // 
            this.cmbIslemTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslemTuru.Items.AddRange(new object[] { "Tümü", "Ekleme", "Güncelleme", "Silme", "Giriş" });
            this.cmbIslemTuru.Location = new System.Drawing.Point(360, 14);
            this.cmbIslemTuru.Size = new System.Drawing.Size(120, 24);
            // 
            // lblLogAra
            // 
            this.lblLogAra.AutoSize = true;
            this.lblLogAra.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblLogAra.Location = new System.Drawing.Point(495, 18);
            this.lblLogAra.Text = "Ara :";
            // 
            // txtLogAra
            // 
            this.txtLogAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtLogAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogAra.ForeColor = System.Drawing.Color.White;
            this.txtLogAra.Location = new System.Drawing.Point(535, 14);
            this.txtLogAra.Size = new System.Drawing.Size(260, 23);
            // 
            // btnLogFiltrele
            // 
            this.btnLogFiltrele.BackColor = System.Drawing.Color.DarkCyan;
            this.btnLogFiltrele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogFiltrele.FlatAppearance.BorderSize = 0;
            this.btnLogFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnLogFiltrele.Location = new System.Drawing.Point(810, 12);
            this.btnLogFiltrele.Size = new System.Drawing.Size(115, 28);
            this.btnLogFiltrele.Text = "FİLTRELE";
            this.btnLogFiltrele.UseVisualStyleBackColor = false;
            this.btnLogFiltrele.Click += new System.EventHandler(this.btnLogFiltrele_Click);
            // 
            // dgvLog
            // 
            this.dgvLog.AllowUserToAddRows = false;
            this.dgvLog.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLog.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.dgvLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvLog.Location = new System.Drawing.Point(15, 55);
            this.dgvLog.ReadOnly = true;
            this.dgvLog.RowHeadersVisible = false;
            this.dgvLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLog.Size = new System.Drawing.Size(910, 390);
            // 
            // tabStok
            // 
            this.tabStok.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.tabStok.Controls.Add(this.dgvStok);
            this.tabStok.Controls.Add(this.btnStokFiltrele);
            this.tabStok.Controls.Add(this.txtStokAra);
            this.tabStok.Controls.Add(this.dtpStokBitis);
            this.tabStok.Controls.Add(this.dtpStokBaslangic);
            this.tabStok.Controls.Add(this.lblStokAra);
            this.tabStok.Controls.Add(this.lblStokTarih);
            this.tabStok.Text = "Stok Hareketleri";
            // 
            // lblStokTarih
            // 
            this.lblStokTarih.AutoSize = true;
            this.lblStokTarih.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblStokTarih.Location = new System.Drawing.Point(15, 18);
            this.lblStokTarih.Text = "Tarih Aralığı :";
            // 
            // dtpStokBaslangic
            // 
            this.dtpStokBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStokBaslangic.Location = new System.Drawing.Point(115, 14);
            this.dtpStokBaslangic.Size = new System.Drawing.Size(110, 23);
            // 
            // dtpStokBitis
            // 
            this.dtpStokBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStokBitis.Location = new System.Drawing.Point(235, 14);
            this.dtpStokBitis.Size = new System.Drawing.Size(110, 23);
            // 
            // lblStokAra
            // 
            this.lblStokAra.AutoSize = true;
            this.lblStokAra.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblStokAra.Location = new System.Drawing.Point(365, 18);
            this.lblStokAra.Text = "Parça / Personel Ara :";
            // 
            // txtStokAra
            // 
            this.txtStokAra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.txtStokAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStokAra.ForeColor = System.Drawing.Color.White;
            this.txtStokAra.Location = new System.Drawing.Point(520, 14);
            this.txtStokAra.Size = new System.Drawing.Size(275, 23);
            // 
            // btnStokFiltrele
            // 
            this.btnStokFiltrele.BackColor = System.Drawing.Color.DarkCyan;
            this.btnStokFiltrele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStokFiltrele.FlatAppearance.BorderSize = 0;
            this.btnStokFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStokFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnStokFiltrele.Location = new System.Drawing.Point(810, 12);
            this.btnStokFiltrele.Size = new System.Drawing.Size(115, 28);
            this.btnStokFiltrele.Text = "FİLTRELE";
            this.btnStokFiltrele.UseVisualStyleBackColor = false;
            this.btnStokFiltrele.Click += new System.EventHandler(this.btnStokFiltrele_Click);
            // 
            // dgvStok
            // 
            this.dgvStok.AllowUserToAddRows = false;
            this.dgvStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStok.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(47)))), ((int)(((byte)(58)))));
            this.dgvStok.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStok.Location = new System.Drawing.Point(15, 55);
            this.dgvStok.ReadOnly = true;
            this.dgvStok.RowHeadersVisible = false;
            this.dgvStok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStok.Size = new System.Drawing.Size(910, 390);
            // 
            // frmLogKayitlari
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(36)))), ((int)(((byte)(49)))));
            this.ClientSize = new System.Drawing.Size(950, 530);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmLogKayitlari";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmLogKayitlari_Load);
            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.tabLog.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLog)).EndInit();
            this.tabStok.ResumeLayout(false);
            this.tabStok.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStok)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabLog;
        private System.Windows.Forms.TabPage tabStok;
        private System.Windows.Forms.Label lblLogTarih;
        private System.Windows.Forms.DateTimePicker dtpLogBaslangic;
        private System.Windows.Forms.DateTimePicker dtpLogBitis;
        private System.Windows.Forms.ComboBox cmbIslemTuru;
        private System.Windows.Forms.Label lblLogAra;
        private System.Windows.Forms.TextBox txtLogAra;
        private System.Windows.Forms.Button btnLogFiltrele;
        private System.Windows.Forms.DataGridView dgvLog;
        private System.Windows.Forms.Label lblStokTarih;
        private System.Windows.Forms.DateTimePicker dtpStokBaslangic;
        private System.Windows.Forms.DateTimePicker dtpStokBitis;
        private System.Windows.Forms.Label lblStokAra;
        private System.Windows.Forms.TextBox txtStokAra;
        private System.Windows.Forms.Button btnStokFiltrele;
        private System.Windows.Forms.DataGridView dgvStok;
    }
}