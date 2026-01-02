using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace MasterMindGame
{
    public partial class FrmKayit : Form

    {
        // Bağlantı string'ini doğrudan burada tanımlayalım
        string connectionString = "Server=DESKTOP-P0M64H3\\SQLEXPRESS01;Initial Catalog=MasterMindGame;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";
        public FrmKayit()
        {
            InitializeComponent();
        }
        // SHA256 ile parola hashleme
        private string ParolaHashle(string parola)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(parola));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private void btnkayitol_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = tbxkullaniciadi.Text.Trim();
            string parola = tbxparola.Text.Trim();
            string ad = tbxad.Text.Trim();
            string soyad = tbxsoyad.Text.Trim();
            string eposta = tbxeposta.Text.Trim();
            string telefon = tbxtelefon.Text.Trim();

            // 2. Basit bir boş alan kontrolü
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(parola))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve parola alanlarını doldurun!", "Uyarı");
                return;
            }

            // 3. Parolayı hashleyelim (Kodlanmış hale getirelim)
            string hashliParola = ParolaHashle(parola);

            // 4. Veritabanı İşlemi
            try
            {
                // SqlHelper sınıfındaki bağlantı dizesini kullanıyoruz
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    // SQL Sorgusu (Sütun isimlerinin veritabanındakiyle aynı olduğundan emin olun)
                    string sorgu = "INSERT INTO Oyuncuveri (OyuncuAdi, ParolaHash, Ad, Soyad, Email, Telefon) " +
                                   "VALUES (@p1, @p2, @p3, @p4, @p5, @p6)";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        // SQL Injection saldırılarını önlemek için Parametre kullanıyoruz
                        komut.Parameters.AddWithValue("@p1", kullaniciAdi);
                        komut.Parameters.AddWithValue("@p2", hashliParola);
                        komut.Parameters.AddWithValue("@p3", ad);
                        komut.Parameters.AddWithValue("@p4", soyad);
                        komut.Parameters.AddWithValue("@p5", eposta);
                        komut.Parameters.AddWithValue("@p6", telefon);

                        baglanti.Open();
                        int etkilenenSatir = komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show("Kaydınız başarıyla tamamlandı! Şimdi giriş yapabilirsiniz.", "Bilgi");

                            // Kayıt başarılıysa giriş ekranına dönelim
                            this.Close();
                        }
                        FrmGiris frmGiris = new FrmGiris();
                        frmGiris.Show();
                        this.Hide();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanına kaydedilirken bir hata oluştu: " + ex.Message, "Hata");
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
         
        }
    
          

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
