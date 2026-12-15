using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class frmSistemAyarlari : Form
    {
        public frmSistemAyarlari()
        {
            InitializeComponent();
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSistemAyarlari_Load(object sender, EventArgs e)
        {
            AyarlariYukle();
        }

        private void AyarlariYukle()
        {
            using (SqlConnection con = new SqlConnection(Ayar.conString))
            {
                con.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT TOP 1 * FROM SistemAyarlari", con);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.Read())
                {
                    numKritikStok.Value = Convert.ToDecimal(dr1["KritikStokLimiti"]);
                    numGunlukLimit.Value = Convert.ToDecimal(dr1["GunlukKayitLimiti"]);
                    chcOtomatikMail.Checked = Convert.ToBoolean(dr1["OtomatikMailGonder"]);
                }
                dr1.Close();

                SqlCommand cmd2 = new SqlCommand("SELECT TOP 1 * FROM MailAyarlari", con);
                SqlDataReader dr2 = cmd2.ExecuteReader();
                if (dr2.Read())
                {
                    txtGonderenMail.Text = dr2["GonderenMail"].ToString();
                    string dbSifre = dr2["Sifre"].ToString();
                    try { txtMailSifre.Text = Ayar.SifreCoz(dbSifre, Ayar.AnahtarKelime); } catch { txtMailSifre.Text = dbSifre; }
                    txtSmtp.Text = dr2["SmtpSunucu"].ToString();
                    txtPort.Text = dr2["Port"].ToString();
                    chcSSL.Checked = Convert.ToBoolean(dr2["SSL"]);
                }
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Ayar.conString))
                {
                    con.Open();

                    SqlCommand cmd1 = new SqlCommand(
                        "UPDATE SistemAyarlari SET KritikStokLimiti=@p1, GunlukKayitLimiti=@p2, OtomatikMailGonder=@p3", con);
                    cmd1.Parameters.AddWithValue("@p1", (int)numKritikStok.Value);
                    cmd1.Parameters.AddWithValue("@p2", (int)numGunlukLimit.Value);
                    cmd1.Parameters.AddWithValue("@p3", chcOtomatikMail.Checked ? 1 : 0);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand(
                        "UPDATE MailAyarlari SET GonderenMail=@p1, Sifre=@p2, SmtpSunucu=@p3, Port=@p4, SSL=@p5", con);
                    cmd2.Parameters.AddWithValue("@p1", txtGonderenMail.Text.Trim());
                    cmd2.Parameters.AddWithValue("@p2", string.IsNullOrWhiteSpace(txtMailSifre.Text) ? "" : Ayar.Sifrele(txtMailSifre.Text.Trim(), Ayar.AnahtarKelime));
                    cmd2.Parameters.AddWithValue("@p3", txtSmtp.Text.Trim());
                    cmd2.Parameters.AddWithValue("@p4", int.TryParse(txtPort.Text.Trim(), out int port) ? port : 587);
                    cmd2.Parameters.AddWithValue("@p5", chcSSL.Checked ? 1 : 0);
                    cmd2.ExecuteNonQuery();
                    Ayar.LogEkle("Güncelleme", "SistemAyarlari", "Kritik stok/günlük limit ve SMTP mail ayarları güncellendi.");
                }

                MessageBox.Show("Sistem, limit ve mail ayarları başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydetme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTestMail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTestAlici.Text))
            {
                MessageBox.Show("Lütfen test maili gönderilecek alıcı adresini yazın.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnKaydet_Click(sender, e); // Önce güncel ayarları kaydet

            if (Ayar.MailGonder(txtTestAlici.Text.Trim(), "Teknik Servis - Test Maili", "SMTP mail ayarlarınız başarıyla çalışmaktadır.", out string hata))
            {
                MessageBox.Show("Test maili başarıyla gönderildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Mail gönderilemedi: " + hata, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}