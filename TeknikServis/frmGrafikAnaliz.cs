using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace TeknikServis
{
    public partial class frmGrafikAnaliz : Form
    {
        private bool formYuklendi = false;

        public frmGrafikAnaliz()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmGrafikAnaliz_Load(object sender, EventArgs e)
        {
            // Yılları doldur
            int buYil = DateTime.Now.Year;
            for (int y = buYil - 2; y <= buYil + 1; y++)
            {
                cmbYil.Items.Add(y);
            }
            cmbYil.SelectedItem = buYil;
            cmbAy.SelectedIndex = DateTime.Now.Month - 1; // Varsayılan: Bu Ay

            PersonelleriDoldur();
            GrafikTemalariniAyarla();
            formYuklendi = true;

            TumGrafikleriCiz();
        }

        private void PersonelleriDoldur()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT 0 AS PersonelID, N'Tüm Personeller (Genel Aylık)' AS AdSoyad " +
                    "UNION ALL " +
                    "SELECT PersonelID, AdSoyad FROM Personel WHERE Silindi=0", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbPersonel.DisplayMember = "AdSoyad";
                cmbPersonel.ValueMember = "PersonelID";
                cmbPersonel.DataSource = dt;
                cmbPersonel.SelectedIndex = 0;
            }
        }

        private void GrafikTemalariniAyarla()
        {
            Chart[] grafikler = { chartGunlukPerformans, chartTamirDurum, chartCihazTuru, chartMarkaDagilim };
            foreach (Chart ch in grafikler)
            {
                ch.BackColor = Color.FromArgb(45, 47, 58);
                ch.ChartAreas[0].BackColor = Color.FromArgb(45, 47, 58);
                ch.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.WhiteSmoke;
                ch.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.WhiteSmoke;
                ch.ChartAreas[0].AxisX.LineColor = Color.Gray;
                ch.ChartAreas[0].AxisY.LineColor = Color.Gray;
                ch.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(60, 63, 75);
                ch.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(60, 63, 75);
                ch.ChartAreas[0].AxisY.IntervalAutoMode = IntervalAutoMode.VariableCount;

                ch.Legends[0].BackColor = Color.FromArgb(45, 47, 58);
                ch.Legends[0].ForeColor = Color.WhiteSmoke;
                ch.Legends[0].Font = new Font("Tahoma", 8.5F, FontStyle.Bold);
            }
        }

        private void btnAnalizEt_Click(object sender, EventArgs e)
        {
            TumGrafikleriCiz();
        }

        private void cmbPersonel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (formYuklendi)
                TumGrafikleriCiz();
        }

        private void TumGrafikleriCiz()
        {
            if (cmbAy.SelectedIndex < 0 || cmbYil.SelectedItem == null || cmbPersonel.SelectedValue == null) return;

            int seciliAy = cmbAy.SelectedIndex + 1;
            int seciliYil = Convert.ToInt32(cmbYil.SelectedItem);
            int seciliPersonelID = Convert.ToInt32(cmbPersonel.SelectedValue);
            string personelAdi = cmbPersonel.Text;

            GunlukPerformansGrafigi(seciliAy, seciliYil, seciliPersonelID, personelAdi);
            TamirNedenDurumGrafigi(seciliAy, seciliYil, seciliPersonelID);
            CihazTuruGrafigi(seciliAy, seciliYil, seciliPersonelID);
            MarkaDagilimGrafigi(seciliAy, seciliYil, seciliPersonelID);
        }

        // 1. GRAFİK: Hangi Gün Kaç Tamir/İşlem Yapılmış (Personel Performans Analizi)
        private void GunlukPerformansGrafigi(int ay, int yil, int personelID, string personelAdi)
        {
            chartGunlukPerformans.Series.Clear();
            chartGunlukPerformans.Titles.Clear();

            string baslik = personelID == 0
                ? $"1. Günlük Tamir Performansı - Tüm Personeller ({cmbAy.Text} {yil})"
                : $"1. Günlük Tamir Performansı - {personelAdi} ({cmbAy.Text} {yil})";

            Title t = chartGunlukPerformans.Titles.Add(baslik);
            t.ForeColor = Color.WhiteSmoke;
            t.Font = new Font("Tahoma", 10F, FontStyle.Bold);

            Series s = new Series("Tamir Sayısı");
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.DarkCyan;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);

            int toplamIslem = 0;
            int calisilanGunSayisi = 0;

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                string sorgu = @"
                    SELECT DAY(IslemTarihi) AS Gun, COUNT(*) AS Adet
                    FROM ArizaDetay
                    WHERE MONTH(IslemTarihi) = @ay AND YEAR(IslemTarihi) = @yil ";

                if (personelID > 0)
                    sorgu += "AND YapanPersonel = @pid ";

                sorgu += "GROUP BY DAY(IslemTarihi) ORDER BY Gun ASC";

                SqlCommand cmd = new SqlCommand(sorgu, con);
                cmd.Parameters.AddWithValue("@ay", ay);
                cmd.Parameters.AddWithValue("@yil", yil);
                if (personelID > 0)
                    cmd.Parameters.AddWithValue("@pid", personelID);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    int gun = Convert.ToInt32(dr["Gun"]);
                    int adet = Convert.ToInt32(dr["Adet"]);
                    s.Points.AddXY($"{gun}.{ay:00}", adet);
                    toplamIslem += adet;
                    calisilanGunSayisi++;
                }
            }

            if (s.Points.Count == 0)
            {
                s.Points.AddXY("Kayıt Yok", 0);
            }

            chartGunlukPerformans.Series.Add(s);
            lblOzetBilgi.Text = $"Seçili Dönem Toplam İşlem: {toplamIslem}  |  Aktif Gün Sayısı: {calisilanGunSayisi}";
        }

        // 2. GRAFİK: Tamir Nedenleri / İşlem Durumları Dağılımı
        private void TamirNedenDurumGrafigi(int ay, int yil, int personelID)
        {
            chartTamirDurum.Series.Clear();
            chartTamirDurum.Titles.Clear();

            Title t = chartTamirDurum.Titles.Add($"2. Tamir Neden & İşlem Durumu Dağılımı ({cmbAy.Text} {yil})");
            t.ForeColor = Color.WhiteSmoke;
            t.Font = new Font("Tahoma", 10F, FontStyle.Bold);

            Series s = new Series("Durumlar");
            s.ChartType = SeriesChartType.Doughnut;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                string sorgu = @"
                    SELECT ISNULL(i.IslemAdi, 'Belirtilmemiş') AS DurumAdi, COUNT(DISTINCT a.KayitID) AS Adet
                    FROM ArizaKayit a
                    LEFT JOIN Islemler i ON a.Durumu = i.IslemID
                    LEFT JOIN ArizaDetay d ON a.KayitID = d.KayitID
                    WHERE MONTH(a.KayitTarihi) = @ay AND YEAR(a.KayitTarihi) = @yil ";

                if (personelID > 0)
                    sorgu += "AND d.YapanPersonel = @pid ";

                sorgu += "GROUP BY i.IslemAdi ORDER BY Adet DESC";

                SqlCommand cmd = new SqlCommand(sorgu, con);
                cmd.Parameters.AddWithValue("@ay", ay);
                cmd.Parameters.AddWithValue("@yil", yil);
                if (personelID > 0)
                    cmd.Parameters.AddWithValue("@pid", personelID);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    string durum = dr["DurumAdi"].ToString();
                    int adet = Convert.ToInt32(dr["Adet"]);
                    int idx = s.Points.AddXY(durum, adet);
                    s.Points[idx].Label = $"{durum} ({adet})";
                }
            }

            if (s.Points.Count == 0)
            {
                s.Points.AddXY("Kayıt Yok", 1);
            }

            chartTamirDurum.Series.Add(s);
        }

        // 3. GRAFİK: Cihaz Türüne Göre Tamir Sayıları
        private void CihazTuruGrafigi(int ay, int yil, int personelID)
        {
            chartCihazTuru.Series.Clear();
            chartCihazTuru.Titles.Clear();

            Title t = chartCihazTuru.Titles.Add($"3. Cihaz Türüne Göre Tamir Dağılımı ({cmbAy.Text} {yil})");
            t.ForeColor = Color.WhiteSmoke;
            t.Font = new Font("Tahoma", 10F, FontStyle.Bold);

            Series s = new Series("Cihaz Türü");
            s.ChartType = SeriesChartType.Bar;
            s.Color = Color.Tomato;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                string sorgu = @"
                    SELECT ISNULL(c.CihazAdi, 'Diğer') AS CihazAdi, COUNT(DISTINCT a.KayitID) AS Adet
                    FROM ArizaKayit a
                    LEFT JOIN Cihazlar c ON a.CihazID = c.CihazID
                    LEFT JOIN ArizaDetay d ON a.KayitID = d.KayitID
                    WHERE MONTH(a.KayitTarihi) = @ay AND YEAR(a.KayitTarihi) = @yil ";

                if (personelID > 0)
                    sorgu += "AND d.YapanPersonel = @pid ";

                sorgu += "GROUP BY c.CihazAdi ORDER BY Adet ASC";

                SqlCommand cmd = new SqlCommand(sorgu, con);
                cmd.Parameters.AddWithValue("@ay", ay);
                cmd.Parameters.AddWithValue("@yil", yil);
                if (personelID > 0)
                    cmd.Parameters.AddWithValue("@pid", personelID);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    s.Points.AddXY(dr["CihazAdi"].ToString(), Convert.ToInt32(dr["Adet"]));
                }
            }

            if (s.Points.Count == 0)
            {
                s.Points.AddXY("Kayıt Yok", 0);
            }

            chartCihazTuru.Series.Add(s);
        }

        // 4. GRAFİK: Marka Bazlı Tamir Dağılımı
        private void MarkaDagilimGrafigi(int ay, int yil, int personelID)
        {
            chartMarkaDagilim.Series.Clear();
            chartMarkaDagilim.Titles.Clear();

            Title t = chartMarkaDagilim.Titles.Add($"4. Marka Bazlı Arıza / Tamir Sayıları ({cmbAy.Text} {yil})");
            t.ForeColor = Color.WhiteSmoke;
            t.Font = new Font("Tahoma", 10F, FontStyle.Bold);

            Series s = new Series("Marka");
            s.ChartType = SeriesChartType.Column;
            s.Color = Color.SeaGreen;
            s.IsValueShownAsLabel = true;
            s.LabelForeColor = Color.White;
            s.Font = new Font("Tahoma", 8.5F, FontStyle.Bold);

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                string sorgu = @"
                    SELECT ISNULL(m.MarkaAdi, 'Diğer') AS MarkaAdi, COUNT(DISTINCT a.KayitID) AS Adet
                    FROM ArizaKayit a
                    LEFT JOIN Markalar m ON a.MarkaID = m.MarkaID
                    LEFT JOIN ArizaDetay d ON a.KayitID = d.KayitID
                    WHERE MONTH(a.KayitTarihi) = @ay AND YEAR(a.KayitTarihi) = @yil ";

                if (personelID > 0)
                    sorgu += "AND d.YapanPersonel = @pid ";

                sorgu += "GROUP BY m.MarkaAdi ORDER BY Adet DESC";

                SqlCommand cmd = new SqlCommand(sorgu, con);
                cmd.Parameters.AddWithValue("@ay", ay);
                cmd.Parameters.AddWithValue("@yil", yil);
                if (personelID > 0)
                    cmd.Parameters.AddWithValue("@pid", personelID);

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    s.Points.AddXY(dr["MarkaAdi"].ToString(), Convert.ToInt32(dr["Adet"]));
                }
            }

            if (s.Points.Count == 0)
            {
                s.Points.AddXY("Kayıt Yok", 0);
            }

            chartMarkaDagilim.Series.Add(s);
        }
    }
}