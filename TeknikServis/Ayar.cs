using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using System.Net;
using System.Net.Mail;

namespace TeknikServis
{
    public class Ayar
    {
        public static string conString = "";
        public static int KullaniciID = 1;
        public static string KullaniciAdi = "";
        public static int YetkiID = 1;
        public static string AnahtarKelime = "TeknikServisKey";

        public static string Sifrele(string sifrelenecekDeger, string anahtar)
        {
            byte[] data = UTF8Encoding.UTF8.GetBytes(sifrelenecekDeger);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(anahtar));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateEncryptor();
                    byte[] results = transform.TransformFinalBlock(data, 0, data.Length);
                    return Convert.ToBase64String(results, 0, results.Length);
                }
            }
        }
        public static void OtomatikBaglantiBul()
        {
            string[] sunucular = { @".\SQLEXPRESS", "localhost", "." };
            foreach (string sunucu in sunucular)
            {
                string testString = $@"Data Source={sunucu};Initial Catalog=TeknikServis;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;";
                try
                {
                    using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(testString))
                    {
                        con.Open();
                        conString = testString; // Hangisi açılırsa onu kullan
                        return;
                    }
                }
                catch { /* Diğer sunucuyu dene */ }
            }
        }
        public static string SifreCoz(string cozulecekDeger, string anahtar)
        {
            byte[] data = Convert.FromBase64String(cozulecekDeger);
            using (MD5CryptoServiceProvider md5 = new MD5CryptoServiceProvider())
            {
                byte[] keys = md5.ComputeHash(UTF8Encoding.UTF8.GetBytes(anahtar));
                using (TripleDESCryptoServiceProvider tripDes = new TripleDESCryptoServiceProvider() { Key = keys, Mode = CipherMode.ECB, Padding = PaddingMode.PKCS7 })
                {
                    ICryptoTransform transform = tripDes.CreateDecryptor();
                    byte[] results = transform.TransformFinalBlock(data, 0, data.Length);
                    return UTF8Encoding.UTF8.GetString(results);
                }
            }
        }

        public static bool XmlOkuVeBaglantiKur()
        {
            string dosyaDizini = Application.StartupPath + "\\Ayarlar.xml";
            if (!File.Exists(dosyaDizini))
            {
                conString = @"Data Source=.\SQLEXPRESS;Initial Catalog=TeknikServis;Integrated Security=True";
                return false;
            }

            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(dosyaDizini);

                string server = xmlDoc.SelectSingleNode("Ayarlar/Sql/Server")?.InnerText ?? ".";
                string database = xmlDoc.SelectSingleNode("Ayarlar/Sql/Database")?.InnerText ?? "TeknikServis";
                string userId = xmlDoc.SelectSingleNode("Ayarlar/Sql/UserID")?.InnerText ?? "";
                string passwordSifreli = xmlDoc.SelectSingleNode("Ayarlar/Sql/Password")?.InnerText ?? "";
                string anahtar = xmlDoc.SelectSingleNode("Ayarlar/Sql/Anahtar")?.InnerText ?? "TeknikServisKey";

                AnahtarKelime = anahtar;

                if (userId.ToLower() == "windows" || string.IsNullOrWhiteSpace(userId))
                {
                    conString = $"Data Source={server};Initial Catalog={database};Integrated Security=True";
                }
                else
                {
                    string cozulmusSifre = SifreCoz(passwordSifreli, anahtar);
                    conString = $"Data Source={server};Initial Catalog={database};User ID={userId};Password={cozulmusSifre}";
                }
                return true;
            }
            catch
            {
                conString = @"Data Source=.\SQLEXPRESS;Initial Catalog=TeknikServis;Integrated Security=True";
                return false;
            }
        }
        public static bool MailGonder(string aliciMail, string konu, string icerik, out string hataMesaji)
        {
            hataMesaji = "";
            try
            {
                string gonderen = "", sifre = "", sunucu = "smtp.gmail.com";
                int port = 587;
                bool ssl = true;

                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(conString))
                {
                    con.Open();
                    System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand("SELECT TOP 1 * FROM MailAyarlari", con);
                    System.Data.SqlClient.SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        gonderen = dr["GonderenMail"].ToString();
                        string dbSifre = dr["Sifre"].ToString();
                        try { sifre = SifreCoz(dbSifre, AnahtarKelime); } catch { sifre = dbSifre; }
                        sunucu = dr["SmtpSunucu"].ToString();
                        port = Convert.ToInt32(dr["Port"]);
                        ssl = Convert.ToBoolean(dr["SSL"]);
                    }
                }

                if (string.IsNullOrWhiteSpace(gonderen) || string.IsNullOrWhiteSpace(sifre))
                {
                    hataMesaji = "Mail ayarları tanımlanmamış. Lütfen Sistem Ayarları > Mail Ayarları kısmını doldurun.";
                    return false;
                }

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(gonderen, "Teknik Servis Otomasyonu");
                mail.To.Add(aliciMail);
                mail.Subject = konu;
                mail.Body = icerik;
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient(sunucu, port);
                smtp.Credentials = new NetworkCredential(gonderen, sifre);
                smtp.EnableSsl = ssl;
                smtp.Send(mail);

                return true;
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }
    }
}