using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmYeniPersonel : Form
    {
        private int seciliPersonelID = 0;

        public frmYeniPersonel()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmYeniPersonel_Load(object sender, EventArgs e)
        {
            YetkileriDoldur();
            PersonelleriListele();
            FormuTemizle();
        }

        private void YetkileriDoldur()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Yetkilendirme", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbYetki.DisplayMember = "YetkiAdi";
                cmbYetki.ValueMember = "YetkiID";
                cmbYetki.DataSource = dt;
                cmbYetki.SelectedIndex = -1;
            }
        }

        private void PersonelleriListele()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PersonelID AS [ID], AdSoyad AS [Ad Soyad], Gorevi AS [Görev], KullaniciAdi AS [Kullanıcı Adı] FROM Personel WHERE Silindi=0 ORDER BY PersonelID ASC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvPersoneller.DataSource = dt;

                if (dgvPersoneller.Columns["ID"] != null)
                {
                    dgvPersoneller.Columns["ID"].FillWeight = 75;
                }
            }
        }

        private void SiradakiPersonelIDGetir()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(PersonelID), 26000000) + 1 FROM Personel", con);
                object sonuc = cmd.ExecuteScalar();
                int sonrakiID = Convert.ToInt32(sonuc);
                txtYeniPersonelID.Text = (sonrakiID < 26000001 ? 26000001 : sonrakiID).ToString();
            }
        }

        private void FormuTemizle()
        {
            seciliPersonelID = 0;
            txtTC.Text = "";
            txtKullaniciAdi.Text = "";
            txtAdSoyad.Text = "";
            txtTelefon.Text = "";
            txtMail.Text = "";
            txtGorev.Text = "";
            cmbYetki.SelectedIndex = -1;
            txtMaas.Text = "";
            txtSifre.Text = "";
            txtAdres.Text = "";

            btnKaydet.Enabled = true;
            btnSil.Enabled = false;
            dgvPersoneller.ClearSelection();
            SiradakiPersonelIDGetir();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void dgvPersoneller_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            seciliPersonelID = Convert.ToInt32(dgvPersoneller.Rows[e.RowIndex].Cells["ID"].Value);

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Personel WHERE PersonelID=@p1", con);
                cmd.Parameters.AddWithValue("@p1", seciliPersonelID);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtYeniPersonelID.Text = dr["PersonelID"].ToString();
                    txtTC.Text = dr["TC"].ToString().Trim();
                    txtKullaniciAdi.Text = dr["KullaniciAdi"].ToString();
                    txtAdSoyad.Text = dr["AdSoyad"].ToString();
                    txtTelefon.Text = dr["Telefon"].ToString();
                    txtMail.Text = dr["Mail"].ToString();
                    txtGorev.Text = dr["Gorevi"].ToString();
                    cmbYetki.SelectedValue = dr["Yetkisi"];
                    txtMaas.Text = dr["Maas"] != DBNull.Value ? dr["Maas"].ToString() : "";
                    txtAdres.Text = dr["Adres"].ToString();

                    string dbSifre = dr["Password"].ToString();
                    try
                    {
                        txtSifre.Text = Ayar.SifreCoz(dbSifre, Ayar.AnahtarKelime);
                    }
                    catch
                    {
                        txtSifre.Text = dbSifre;
                    }

                    btnKaydet.Enabled = false;
                    btnSil.Enabled = true;
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTC.Text) || string.IsNullOrWhiteSpace(txtKullaniciAdi.Text) ||
                string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtTelefon.Text) ||
                string.IsNullOrWhiteSpace(txtMail.Text) || string.IsNullOrWhiteSpace(txtGorev.Text) ||
                cmbYetki.SelectedValue == null || string.IsNullOrWhiteSpace(txtMaas.Text) ||
                string.IsNullOrWhiteSpace(txtSifre.Text) || string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtTC.Text.Trim().Length < 11)
            {
                MessageBox.Show("TC Kimlik numarası 11 haneli olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string yeniAd = txtAdSoyad.Text.Trim();
                string yeniKAdi = txtKullaniciAdi.Text.Trim();

                using (SqlConnection con = new SqlConnection(Ayar.conString))
                {
                    con.Open();
                    SqlCommand kontrol = new SqlCommand("SELECT TC, KullaniciAdi FROM Personel WHERE (TC=@p1 OR KullaniciAdi=@p2) AND Silindi=0", con);
                    kontrol.Parameters.AddWithValue("@p1", txtTC.Text.Trim());
                    kontrol.Parameters.AddWithValue("@p2", yeniKAdi);
                    SqlDataReader dr = kontrol.ExecuteReader();
                    if (dr.Read())
                    {
                        MessageBox.Show("Bu TC veya Kullanıcı Adı sistemde zaten kayıtlı!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    dr.Close();

                    SqlCommand cmd = new SqlCommand("INSERT INTO Personel (TC, KullaniciAdi, AdSoyad, Telefon, Mail, Adres, Gorevi, Yetkisi, CalismaDurumu, Maas, Password, Silindi) VALUES (@p1, @p2, @p3, @p4, @p5, @p6, @p7, @p8, N'Aktif', @p9, @p10, 0)", con);
                    cmd.Parameters.AddWithValue("@p1", txtTC.Text.Trim());
                    cmd.Parameters.AddWithValue("@p2", yeniKAdi);
                    cmd.Parameters.AddWithValue("@p3", yeniAd);
                    cmd.Parameters.AddWithValue("@p4", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@p5", txtMail.Text.Trim());
                    cmd.Parameters.AddWithValue("@p6", txtAdres.Text.Trim());
                    cmd.Parameters.AddWithValue("@p7", txtGorev.Text.Trim().ToUpper());
                    cmd.Parameters.AddWithValue("@p8", cmbYetki.SelectedValue);
                    cmd.Parameters.AddWithValue("@p9", txtMaas.Text.Trim());
                    cmd.Parameters.AddWithValue("@p10", Ayar.Sifrele(txtSifre.Text.Trim(), Ayar.AnahtarKelime));
                    cmd.ExecuteNonQuery();
                }

                Ayar.LogEkle("Ekleme", "Personel", $"{yeniAd} ({yeniKAdi}) sisteme yeni personel olarak eklendi.");

                MessageBox.Show("Yeni personel (" + txtYeniPersonelID.Text + ") başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                PersonelleriListele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliPersonelID == 0) return;

            if (seciliPersonelID == Ayar.KullaniciID)
            {
                MessageBox.Show("Oturumu açık olan kendi personel kaydınızı silemezsiniz!", "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (seciliPersonelID == 26000001)
            {
                MessageBox.Show("Ana sistem yöneticisi (26000001) kaydı silinemez!", "İşlem Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                txtAdSoyad.Text + " (" + seciliPersonelID + ") adlı personelin kaydını silmek istediğinize emin misiniz?",
                "Personel Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    string silinenAd = txtAdSoyad.Text;
                    int silinenId = seciliPersonelID;

                    using (SqlConnection con = new SqlConnection(Ayar.conString))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Personel SET Silindi=1 WHERE PersonelID=@p1", con);
                        cmd.Parameters.AddWithValue("@p1", silinenId);
                        cmd.ExecuteNonQuery();
                    }

                    Ayar.LogEkle("Silme", "Personel", $"{silinenAd} (ID: {silinenId}) personel kaydı silindi.");

                    MessageBox.Show("Personel kaydı başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    PersonelleriListele();
                    FormuTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Silme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}