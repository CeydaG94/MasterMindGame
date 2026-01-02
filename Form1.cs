using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Security.Cryptography;
using System.Text;
namespace MasterMindGame
{
    public partial class FrmGiris : Form
    {
        private string Hashle(string metin)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(metin);
                byte[] hash = sha.ComputeHash(bytes);

                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));

                return sb.ToString();
            }
        }
        // Bağlantı string'ini doğrudan burada tanımlayalım
        string connectionString = "Server=DESKTOP-P0M64H3\\SQLEXPRESS01;Initial Catalog=MasterMindGame;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";
        public FrmGiris()
        {


            InitializeComponent();
        }


        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Yeni kopya oluşturmuyoruz, yukarıda tanımladığımızı gösteriyoruz
            FrmKayit frmKayit = new FrmKayit();
            frmKayit.Show(); //Gösterir, ShowDialog() Kullanılırsa kullanıcı yeni açılan formu kapatmadan eski forma geri dönemez.
            this.Hide(); // İlk formu gizle. this.Close() ile kapatırsak uygulama kapanır.
        }


        private void btnkullanicigiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = tbxad.Text.Trim();
            string parola = tbxparola.Text.Trim();

            // Boş kontrol
            if (string.IsNullOrEmpty(kullaniciAdi) || string.IsNullOrEmpty(parola))  //boşluk kontrolü
            {
                MessageBox.Show("Lütfen kullanıcı adı ve parola giriniz!",
                              "Uyarı",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            // Veritabanı kontrolü
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))// komut göndermek içinsqlcommand nesnesi oluşturuldu
                {
                    conn.Open();

                    string sorgu = "SELECT COUNT(*) FROM OyuncuVeri WHERE OyuncuAdi = @kullaniciAdi AND ParolaHash = @parola";

                    using (SqlCommand cmd = new SqlCommand(sorgu, conn))
                    {
                        cmd.Parameters.AddWithValue("@kullaniciAdi", kullaniciAdi);  //SQL sorgusundaki @kullaniciAdi parametresine C#’taki değişkeni bağlıyor.
                        cmd.Parameters.AddWithValue("@parola", parola);//sql injectionu önler : SQL sorgunu kendi yazdığı komutlarla bozmasıdır.

                        int sonuc = (int)cmd.ExecuteScalar(); //SQL’den tek bir değer döndürür. tek değer döndüren sorgular için

                        if (sonuc > 0)
                        {
                            MessageBox.Show("Giriş başarılı!",
                                          "Başarılı",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);

                            // Oyun modu formuna geç
                            FrmMod frmMod = new FrmMod();
                            frmMod.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Kullanıcı adı veya parola hatalı!",
                                          "Hata",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Error);
                            // ← DÜZELTME 3: Burada form geçişi OLMAMALI!
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message,
                              "Hata",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message,
                              "Hata",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }
    }
}