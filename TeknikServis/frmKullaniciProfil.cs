using System;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmKullaniciProfil : Form
    {
        private string secilenResimYolu = "";

        public frmKullaniciProfil()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmKullaniciProfil_Load(object sender, EventArgs e)
        {
            ProfilBilgileriniYukle();
        }

        private void ProfilBilgileriniYukle()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Personel WHERE PersonelID=@p1", con);
                cmd.Parameters.AddWithValue("@p1", Ayar.KullaniciID);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtPersonelID.Text = dr["PersonelID"].ToString();
                    txtAdSoyad.Text = dr["AdSoyad"].ToString();
                    txtGorev.Text = dr["Gorevi"].ToString();
                    txtTelefon.Text = dr["Telefon"].ToString();
                    txtEposta.Text = dr["Mail"].ToString();
                    txtAdres.Text = dr["Adres"].ToString();

                    lblKartAdSoyad.Text = dr["AdSoyad"].ToString();
                    lblKartMeslek.Text = dr["Gorevi"].ToString().ToUpper();

                    secilenResimYolu = dr["ProfilResmi"] != DBNull.Value ? dr["ProfilResmi"].ToString() : "";
                    if (!string.IsNullOrEmpty(secilenResimYolu) && File.Exists(secilenResimYolu))
                    {
                        picProfil.ImageLocation = secilenResimYolu;
                    }
                }
            }
        }

        private void btnFotoDegistir_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Profil Fotoğrafı Seçin";
                ofd.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string hedefKlasor = Path.Combine(Application.StartupPath, "ProfilResimleri");
                    if (!Directory.Exists(hedefKlasor))
                        Directory.CreateDirectory(hedefKlasor);

                    string dosyaAdi = txtPersonelID.Text + "_" + Path.GetFileName(ofd.FileName);
                    string hedefYol = Path.Combine(hedefKlasor, dosyaAdi);
                    File.Copy(ofd.FileName, hedefYol, true);

                    secilenResimYolu = hedefYol;
                    picProfil.ImageLocation = hedefYol;
                }
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTelefon.Text) || string.IsNullOrWhiteSpace(txtEposta.Text) || string.IsNullOrWhiteSpace(txtAdres.Text))
            {
                MessageBox.Show("Telefon, E-Posta ve Adres alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Ayar.conString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("UPDATE Personel SET Telefon=@p1, Mail=@p2, Adres=@p3, ProfilResmi=@p4 WHERE PersonelID=@id", con);
                    cmd.Parameters.AddWithValue("@p1", txtTelefon.Text.Trim());
                    cmd.Parameters.AddWithValue("@p2", txtEposta.Text.Trim());
                    cmd.Parameters.AddWithValue("@p3", txtAdres.Text.Trim());
                    cmd.Parameters.AddWithValue("@p4", string.IsNullOrEmpty(secilenResimYolu) ? (object)DBNull.Value : secilenResimYolu);
                    cmd.Parameters.AddWithValue("@id", txtPersonelID.Text.Trim());
                    cmd.ExecuteNonQuery();
                    Ayar.LogEkle("Güncelleme", "Personel", txtAdSoyad.Text + " kendi profil iletişim bilgilerini güncelledi.");
                }

                MessageBox.Show("İletişim bilgileriniz başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYeniPersonelFormAc_Click(object sender, EventArgs e)
        {
            frmYeniPersonel yeniForm = new frmYeniPersonel();
            yeniForm.ShowDialog();
        }
    }
}