using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TeknikServis
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Ayar.OtomatikBaglantiBul();
            if (!Ayar.XmlOkuVeBaglantiKur())
            {
                DatabaseBilgileri dbForm = new DatabaseBilgileri();
                this.Hide();
                dbForm.ShowDialog();
            }
        }

        private void lblKapat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string kAdi = txtKullaniciAdi.Text.Trim();
            string girilenSifre = txtSifre.Text.Trim();

            if (string.IsNullOrEmpty(kAdi) || string.IsNullOrEmpty(girilenSifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sifreliParola = Ayar.Sifrele(girilenSifre, Ayar.AnahtarKelime);

                using (SqlConnection con = new SqlConnection(Ayar.conString))
                {
                    con.Open();
                    // Hem TripleDES şifreli parolayı hem de ilk kurulumdaki düz metin şifreyi kontrol eder
                    SqlCommand cmd = new SqlCommand(
                        "SELECT PersonelID, KullaniciAdi, Yetkisi FROM Personel WHERE KullaniciAdi=@p1 AND (Password=@p2 OR Password=@p3) AND Silindi=0", con);
                    cmd.Parameters.AddWithValue("@p1", kAdi);
                    cmd.Parameters.AddWithValue("@p2", sifreliParola);
                    cmd.Parameters.AddWithValue("@p3", girilenSifre);

                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        // Giriş yapan personelin bilgilerini genel ayarlara aktar
                        Ayar.KullaniciID = Convert.ToInt32(dr["PersonelID"]);
                        Ayar.KullaniciAdi = dr["KullaniciAdi"].ToString();
                        Ayar.YetkiID = dr["Yetkisi"] != DBNull.Value ? Convert.ToInt32(dr["Yetkisi"]) : 2;

                        frmAnasayfa anasayfa = new frmAnasayfa();
                        anasayfa.lblKullaniciAdi.Text = Ayar.KullaniciAdi;
                        this.Hide();
                        anasayfa.Show();
                    }
                    else
                    {
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}