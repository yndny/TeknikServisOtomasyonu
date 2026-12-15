using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmRolYonetimi : Form
    {
        private int seciliYetkiID = 0;

        public frmRolYonetimi()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmRolYonetimi_Load(object sender, EventArgs e)
        {
            RolleriListele();
        }

        private void RolleriListele()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT YetkiID, YetkiAdi FROM Yetkilendirme ORDER BY YetkiID ASC", con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                lstRoller.DisplayMember = "YetkiAdi";
                lstRoller.ValueMember = "YetkiID";
                lstRoller.DataSource = dt;
            }
        }

        private void lstRoller_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRoller.SelectedValue == null || !(lstRoller.SelectedValue is int)) return;

            seciliYetkiID = Convert.ToInt32(lstRoller.SelectedValue);

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Yetkilendirme WHERE YetkiID=@p1", con);
                cmd.Parameters.AddWithValue("@p1", seciliYetkiID);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtRolAdi.Text = dr["YetkiAdi"].ToString();
                    chcPersonelEkle.Checked = Convert.ToBoolean(dr["PersonelEkle"]);
                    chcPersonelSil.Checked = Convert.ToBoolean(dr["PersonelSil"]);
                    chcKayitAcma.Checked = Convert.ToBoolean(dr["KayitAcma"]);
                    chcKayitTamamlama.Checked = Convert.ToBoolean(dr["KayitTamamlama"]);
                    chcYedekParca.Checked = Convert.ToBoolean(dr["YedekParcaIslemleri"]);
                    chcCariIslemler.Checked = Convert.ToBoolean(dr["CariIslemleri"]);
                    chcSistemAyarlari.Checked = Convert.ToBoolean(dr["SistemAyarlari"]);
                }
            }
        }

        private void btnYeniRol_Click(object sender, EventArgs e)
        {
            seciliYetkiID = 0;
            txtRolAdi.Text = "";
            chcPersonelEkle.Checked = false;
            chcPersonelSil.Checked = false;
            chcKayitAcma.Checked = false;
            chcKayitTamamlama.Checked = false;
            chcYedekParca.Checked = false;
            chcCariIslemler.Checked = false;
            chcSistemAyarlari.Checked = false;
            txtRolAdi.Focus();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRolAdi.Text))
            {
                MessageBox.Show("Lütfen rol adını giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd;
                if (seciliYetkiID > 0)
                {
                    cmd = new SqlCommand(
                        "UPDATE Yetkilendirme SET YetkiAdi=@ad, PersonelEkle=@p1, PersonelSil=@p2, KayitAcma=@p3, KayitTamamlama=@p4, YedekParcaIslemleri=@p5, CariIslemleri=@p6, SistemAyarlari=@p7 WHERE YetkiID=@id", con);
                    cmd.Parameters.AddWithValue("@id", seciliYetkiID);
                }
                else
                {
                    cmd = new SqlCommand(
                        "INSERT INTO Yetkilendirme (YetkiAdi, PersonelEkle, PersonelSil, KayitAcma, KayitTamamlama, YedekParcaIslemleri, CariIslemleri, SistemAyarlari) VALUES (@ad, @p1, @p2, @p3, @p4, @p5, @p6, @p7)", con);
                }

                cmd.Parameters.AddWithValue("@ad", txtRolAdi.Text.Trim());
                cmd.Parameters.AddWithValue("@p1", chcPersonelEkle.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p2", chcPersonelSil.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p3", chcKayitAcma.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p4", chcKayitTamamlama.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p5", chcYedekParca.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p6", chcCariIslemler.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("@p7", chcSistemAyarlari.Checked ? 1 : 0);
                cmd.ExecuteNonQuery();
                Ayar.LogEkle(seciliYetkiID > 0 ? "Güncelleme" : "Ekleme", "Yetkilendirme", txtRolAdi.Text.Trim() + " rol yetkileri kaydedildi.");
            }

            MessageBox.Show("Rol ve yetkiler başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            RolleriListele();
        }
    }
}