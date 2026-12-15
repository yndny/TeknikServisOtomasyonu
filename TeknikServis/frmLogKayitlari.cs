using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmLogKayitlari : Form
    {
        public frmLogKayitlari()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogKayitlari_Load(object sender, EventArgs e)
        {
            dtpLogBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpLogBitis.Value = DateTime.Today;
            cmbIslemTuru.SelectedIndex = 0;

            dtpStokBaslangic.Value = DateTime.Today.AddDays(-7);
            dtpStokBitis.Value = DateTime.Today;

            LoglariListele();
            StokHareketleriniListele();
        }

        private void LoglariListele()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                string sorgu = @"SELECT LogID AS [ID], KullaniciAdi AS [Kullanıcı], IslemTuru AS [İşlem], 
                                 TabloAdi AS [Modül/Tablo], Aciklama AS [Açıklama], Tarih 
                                 FROM LogKayitlari 
                                 WHERE Tarih >= @bas AND Tarih < @bit ";

                if (cmbIslemTuru.SelectedIndex > 0)
                    sorgu += "AND IslemTuru = @tur ";

                if (!string.IsNullOrWhiteSpace(txtLogAra.Text))
                    sorgu += "AND (KullaniciAdi LIKE @ara OR TabloAdi LIKE @ara OR Aciklama LIKE @ara) ";

                sorgu += "ORDER BY LogID DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, con);
                da.SelectCommand.Parameters.AddWithValue("@bas", dtpLogBaslangic.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@bit", dtpLogBitis.Value.Date.AddDays(1));
                if (cmbIslemTuru.SelectedIndex > 0)
                    da.SelectCommand.Parameters.AddWithValue("@tur", cmbIslemTuru.SelectedItem.ToString());
                if (!string.IsNullOrWhiteSpace(txtLogAra.Text))
                    da.SelectCommand.Parameters.AddWithValue("@ara", "%" + txtLogAra.Text.Trim() + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvLog.DataSource = dt;
            }
        }

        private void StokHareketleriniListele()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                string sorgu = @"SELECT HareketID AS [ID], ParcaAdi AS [Parça Adı], KullaniciAdi AS [Personel], 
                                 IslemTuru AS [İşlem Türü], Adet, Aciklama AS [Açıklama], Tarih 
                                 FROM StokHareketleri 
                                 WHERE Tarih >= @bas AND Tarih < @bit ";

                if (!string.IsNullOrWhiteSpace(txtStokAra.Text))
                    sorgu += "AND (ParcaAdi LIKE @ara OR KullaniciAdi LIKE @ara OR Aciklama LIKE @ara) ";

                sorgu += "ORDER BY HareketID DESC";

                SqlDataAdapter da = new SqlDataAdapter(sorgu, con);
                da.SelectCommand.Parameters.AddWithValue("@bas", dtpStokBaslangic.Value.Date);
                da.SelectCommand.Parameters.AddWithValue("@bit", dtpStokBitis.Value.Date.AddDays(1));
                if (!string.IsNullOrWhiteSpace(txtStokAra.Text))
                    da.SelectCommand.Parameters.AddWithValue("@ara", "%" + txtStokAra.Text.Trim() + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvStok.DataSource = dt;
            }
        }

        private void btnLogFiltrele_Click(object sender, EventArgs e) => LoglariListele();
        private void btnStokFiltrele_Click(object sender, EventArgs e) => StokHareketleriniListele();
    }
}