using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmCariIslemler : Form
    {
        private int seciliCariID = 0;

        public frmCariIslemler()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmCariIslemler_Load(object sender, EventArgs e)
        {
            cmbIslemTuru.SelectedIndex = 0;
            CarileriListele();
        }

        private void CarileriListele(string arama = "")
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                string sorgu = "SELECT CariID AS [ID], MusteriFirma AS [Müşteri / Firma], IslemTuru AS [Tür], Tutar AS [Tutar (TL)], Aciklama AS [Açıklama], Tarih FROM CariHareketler ";
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sorgu += "WHERE MusteriFirma LIKE @ara OR Aciklama LIKE @ara ";
                }
                sorgu += "ORDER BY CariID DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, con);
                if (!string.IsNullOrWhiteSpace(arama))
                {
                    da.SelectCommand.Parameters.AddWithValue("@ara", "%" + arama + "%");
                }

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvCari.DataSource = dt;

                decimal toplamGelir = 0, toplamGider = 0;
                foreach (DataRow row in dt.Rows)
                {
                    decimal tutar = Convert.ToDecimal(row["Tutar (TL)"]);
                    if (row["Tür"].ToString() == "Gelir")
                        toplamGelir += tutar;
                    else
                        toplamGider += tutar;
                }

                lblToplamGelir.Text = $"Toplam Gelir: {toplamGelir:N2} TL";
                lblToplamGider.Text = $"Toplam Gider: {toplamGider:N2} TL";
                lblNetBakiye.Text = $"Net Bakiye: {(toplamGelir - toplamGider):N2} TL";
            }
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            CarileriListele(txtAra.Text.Trim());
        }

        private void dgvCari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCari.Rows[e.RowIndex];
            seciliCariID = Convert.ToInt32(row.Cells["ID"].Value);
            txtMusteri.Text = row.Cells["Müşteri / Firma"].Value.ToString();
            cmbIslemTuru.SelectedItem = row.Cells["Tür"].Value.ToString();
            txtTutar.Text = row.Cells["Tutar (TL)"].Value.ToString();
            txtAciklama.Text = row.Cells["Açıklama"].Value.ToString();
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            seciliCariID = 0;
            txtMusteri.Clear();
            cmbIslemTuru.SelectedIndex = 0;
            txtTutar.Clear();
            txtAciklama.Clear();
            txtMusteri.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMusteri.Text) || !decimal.TryParse(txtTutar.Text.Trim(), out decimal tutar))
            {
                MessageBox.Show("Lütfen müşteri/firma adını ve geçerli bir tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string islemTipi = seciliCariID > 0 ? "Güncelleme" : "Ekleme";
            string musteriAd = txtMusteri.Text.Trim();
            string tur = cmbIslemTuru.SelectedItem.ToString();

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd;
                if (seciliCariID > 0)
                {
                    cmd = new SqlCommand(
                        "UPDATE CariHareketler SET MusteriFirma=@p1, IslemTuru=@p2, Tutar=@p3, Aciklama=@p4 WHERE CariID=@id", con);
                    cmd.Parameters.AddWithValue("@id", seciliCariID);
                }
                else
                {
                    cmd = new SqlCommand(
                        "INSERT INTO CariHareketler (MusteriFirma, IslemTuru, Tutar, Aciklama, PersonelID) VALUES (@p1, @p2, @p3, @p4, @p5)", con);
                    cmd.Parameters.AddWithValue("@p5", Ayar.KullaniciID > 0 ? (object)Ayar.KullaniciID : DBNull.Value);
                }

                cmd.Parameters.AddWithValue("@p1", musteriAd);
                cmd.Parameters.AddWithValue("@p2", tur);
                cmd.Parameters.AddWithValue("@p3", tutar);
                cmd.Parameters.AddWithValue("@p4", txtAciklama.Text.Trim());
                cmd.ExecuteNonQuery();
            }

            Ayar.LogEkle(islemTipi, "CariHareketler", $"{musteriAd} için {tutar:N2} TL ({tur}) cari kaydı {(islemTipi == "Ekleme" ? "eklendi" : "güncellendi")}.");

            MessageBox.Show("Cari kayıt başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnTemizle_Click(sender, e);
            CarileriListele(txtAra.Text.Trim());
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliCariID == 0)
            {
                MessageBox.Show("Lütfen silmek istediğiniz kaydı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili cari kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int silinenId = seciliCariID;
                string silinenMusteri = txtMusteri.Text.Trim();

                using (SqlConnection con = new SqlConnection(Ayar.conString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM CariHareketler WHERE CariID=@id", con);
                    cmd.Parameters.AddWithValue("@id", silinenId);
                    cmd.ExecuteNonQuery();
                }

                Ayar.LogEkle("Silme", "CariHareketler", $"{silinenId} ID'li ({silinenMusteri}) cari kaydı silindi.");

                btnTemizle_Click(sender, e);
                CarileriListele(txtAra.Text.Trim());
            }
        }
    }
}