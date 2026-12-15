namespace TeknikServis
{
    partial class frmGrafikAnaliz
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea4 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend4 = new System.Windows.Forms.DataVisualization.Charting.Legend();

            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.btnKapat = new System.Windows.Forms.Button();
            this.pnlFiltre = new System.Windows.Forms.Panel();
            this.lblAy = new System.Windows.Forms.Label();
            this.cmbAy = new System.Windows.Forms.ComboBox();
            this.lblYil = new System.Windows.Forms.Label();
            this.cmbYil = new System.Windows.Forms.ComboBox();
            this.lblPersonel = new System.Windows.Forms.Label();
            this.cmbPersonel = new System.Windows.Forms.ComboBox();
            this.btnAnalizEt = new System.Windows.Forms.Button();
            this.lblOzetBilgi = new System.Windows.Forms.Label();
            this.tblGrafikler = new System.Windows.Forms.TableLayoutPanel();
            this.chartGunlukPerformans = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTamirDurum = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartCihazTuru = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartMarkaDagilim = new System.Windows.Forms.DataVisualization.Charting.Chart();

            this.pnlUst.SuspendLayout();
            this.pnlFiltre.SuspendLayout();
            this.tblGrafikler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukPerformans)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTamirDurum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCihazTuru)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMarkaDagilim)).BeginInit();
            this.SuspendLayout();

            // pnlUst
            this.pnlUst.BackColor = System.Drawing.Color.DarkCyan;
            this.pnlUst.Controls.Add(this.lblBaslik);
            this.pnlUst.Controls.Add(this.btnKapat);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(0, 0);
            this.pnlUst.Size = new System.Drawing.Size(1240, 42);

            // lblBaslik
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBaslik.Location = new System.Drawing.Point(15, 11);
            this.lblBaslik.Text = "TEKNİK SERVİS - GRAFİK VE PERSONEL PERFORMANS ANALİZİ";

            // btnKapat
            this.btnKapat.BackColor = System.Drawing.Color.Firebrick;
            this.btnKapat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKapat.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnKapat.FlatAppearance.BorderSize = 0;
            this.btnKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKapat.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold);
            this.btnKapat.ForeColor = System.Drawing.Color.White;
            this.btnKapat.Location = new System.Drawing.Point(1195, 0);
            this.btnKapat.Size = new System.Drawing.Size(45, 42);
            this.btnKapat.Text = "X";
            this.btnKapat.UseVisualStyleBackColor = false;
            this.btnKapat.Click += new System.EventHandler(this.btnKapat_Click);

            // pnlFiltre
            this.pnlFiltre.BackColor = System.Drawing.Color.FromArgb(45, 47, 58);
            this.pnlFiltre.Controls.Add(this.lblOzetBilgi);
            this.pnlFiltre.Controls.Add(this.btnAnalizEt);
            this.pnlFiltre.Controls.Add(this.cmbPersonel);
            this.pnlFiltre.Controls.Add(this.lblPersonel);
            this.pnlFiltre.Controls.Add(this.cmbYil);
            this.pnlFiltre.Controls.Add(this.lblYil);
            this.pnlFiltre.Controls.Add(this.cmbAy);
            this.pnlFiltre.Controls.Add(this.lblAy);
            this.pnlFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltre.Location = new System.Drawing.Point(0, 42);
            this.pnlFiltre.Size = new System.Drawing.Size(1240, 55);

            // lblAy
            this.lblAy.AutoSize = true;
            this.lblAy.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAy.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblAy.Location = new System.Drawing.Point(15, 19);
            this.lblAy.Text = "Ay :";

            // cmbAy
            this.cmbAy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAy.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.cmbAy.Items.AddRange(new object[] {
                "Ocak", "Şubat", "Mart", "Nisan", "Mayıs", "Haziran",
                "Temmuz", "Ağustos", "Eylül", "Ekim", "Kasım", "Aralık"
            });
            this.cmbAy.Location = new System.Drawing.Point(50, 15);
            this.cmbAy.Size = new System.Drawing.Size(115, 24);

            // lblYil
            this.lblYil.AutoSize = true;
            this.lblYil.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblYil.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblYil.Location = new System.Drawing.Point(180, 19);
            this.lblYil.Text = "Yıl :";

            // cmbYil
            this.cmbYil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYil.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.cmbYil.Location = new System.Drawing.Point(215, 15);
            this.cmbYil.Size = new System.Drawing.Size(85, 24);

            // lblPersonel
            this.lblPersonel.AutoSize = true;
            this.lblPersonel.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPersonel.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblPersonel.Location = new System.Drawing.Point(320, 19);
            this.lblPersonel.Text = "Personel Filtresi :";

            // cmbPersonel
            this.cmbPersonel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPersonel.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.cmbPersonel.Location = new System.Drawing.Point(450, 15);
            this.cmbPersonel.Size = new System.Drawing.Size(210, 24);
            this.cmbPersonel.SelectedIndexChanged += new System.EventHandler(this.cmbPersonel_SelectedIndexChanged);

            // btnAnalizEt
            this.btnAnalizEt.BackColor = System.Drawing.Color.DarkCyan;
            this.btnAnalizEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnalizEt.FlatAppearance.BorderSize = 0;
            this.btnAnalizEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalizEt.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnalizEt.ForeColor = System.Drawing.Color.White;
            this.btnAnalizEt.Location = new System.Drawing.Point(675, 13);
            this.btnAnalizEt.Size = new System.Drawing.Size(130, 29);
            this.btnAnalizEt.Text = "ANALİZ ET";
            this.btnAnalizEt.UseVisualStyleBackColor = false;
            this.btnAnalizEt.Click += new System.EventHandler(this.btnAnalizEt_Click);

            // lblOzetBilgi
            this.lblOzetBilgi.AutoSize = true;
            this.lblOzetBilgi.Font = new System.Drawing.Font("Tahoma", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOzetBilgi.ForeColor = System.Drawing.Color.Tomato;
            this.lblOzetBilgi.Location = new System.Drawing.Point(825, 19);
            this.lblOzetBilgi.Text = "Toplam İşlem: 0";

            // tblGrafikler (2x2 Düzen)
            this.tblGrafikler.ColumnCount = 2;
            this.tblGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblGrafikler.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblGrafikler.RowCount = 2;
            this.tblGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblGrafikler.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblGrafikler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblGrafikler.Padding = new System.Windows.Forms.Padding(10);
            this.tblGrafikler.Controls.Add(this.chartGunlukPerformans, 0, 0);
            this.tblGrafikler.Controls.Add(this.chartTamirDurum, 1, 0);
            this.tblGrafikler.Controls.Add(this.chartCihazTuru, 0, 1);
            this.tblGrafikler.Controls.Add(this.chartMarkaDagilim, 1, 1);

            // Chart 1: Günlük Performans
            chartArea1.Name = "ChartArea1";
            this.chartGunlukPerformans.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartGunlukPerformans.Legends.Add(legend1);
            this.chartGunlukPerformans.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartGunlukPerformans.Margin = new System.Windows.Forms.Padding(6);

            // Chart 2: Tamir Neden / Durum
            chartArea2.Name = "ChartArea1";
            this.chartTamirDurum.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartTamirDurum.Legends.Add(legend2);
            this.chartTamirDurum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTamirDurum.Margin = new System.Windows.Forms.Padding(6);

            // Chart 3: Cihaz Türü
            chartArea3.Name = "ChartArea1";
            this.chartCihazTuru.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartCihazTuru.Legends.Add(legend3);
            this.chartCihazTuru.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartCihazTuru.Margin = new System.Windows.Forms.Padding(6);

            // Chart 4: Marka Dağılımı
            chartArea4.Name = "ChartArea1";
            this.chartMarkaDagilim.ChartAreas.Add(chartArea4);
            legend4.Name = "Legend1";
            this.chartMarkaDagilim.Legends.Add(legend4);
            this.chartMarkaDagilim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartMarkaDagilim.Margin = new System.Windows.Forms.Padding(6);

            // frmGrafikAnaliz
            this.BackColor = System.Drawing.Color.FromArgb(34, 36, 49);
            this.ClientSize = new System.Drawing.Size(1240, 720);
            this.Controls.Add(this.tblGrafikler);
            this.Controls.Add(this.pnlFiltre);
            this.Controls.Add(this.pnlUst);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "frmGrafikAnaliz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmGrafikAnaliz_Load);

            this.pnlUst.ResumeLayout(false);
            this.pnlUst.PerformLayout();
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            this.tblGrafikler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartGunlukPerformans)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTamirDurum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartCihazTuru)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartMarkaDagilim)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Button btnKapat;
        private System.Windows.Forms.Panel pnlFiltre;
        private System.Windows.Forms.Label lblAy;
        private System.Windows.Forms.ComboBox cmbAy;
        private System.Windows.Forms.Label lblYil;
        private System.Windows.Forms.ComboBox cmbYil;
        private System.Windows.Forms.Label lblPersonel;
        private System.Windows.Forms.ComboBox cmbPersonel;
        private System.Windows.Forms.Button btnAnalizEt;
        private System.Windows.Forms.Label lblOzetBilgi;
        private System.Windows.Forms.TableLayoutPanel tblGrafikler;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartGunlukPerformans;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTamirDurum;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartCihazTuru;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartMarkaDagilim;
    }
}