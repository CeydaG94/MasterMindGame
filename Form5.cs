using System;
using System.Collections.Generic;//listeler için
using System.ComponentModel;
using System.Data;//veri işlemleri için
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;//Stopwatch (süre ölçmek için)
using System.Data.SqlClient;
using Microsoft.VisualBasic;//InputBox (oyuncu adını almak için)

namespace MasterMindGame
{
    public partial class Frmrenktahmin : Form
    {
        //AcceptButton = btnTahminEt
        DateTime oyunBaslangic; //oyunun başlama ve bitiş zamanı
        DateTime oyunBitis;
        private Stopwatch oyunSuresi; //saniye bazında net süre ölçmek için

        // Oyun değişkenleri
        private string GizliRenkKodu = "";
        private int KalanHak = 10;
        private const int ToplamHak = 10;
        private const int HaneSayisi = 4;

        // Renk harfleri: K=Kırmızı, M=Mavi, Y=Yeşil, S=Sarı
        private readonly string[] MevcutRenkler = { "K", "M", "Y", "S" };
        public Frmrenktahmin()
        {
            InitializeComponent();
            OyunuBaslat();
        }
        public Frmrenktahmin(int hane) : base()
        {
            InitializeComponent();
            OyunuBaslat();
        }
        private void OyunuBaslat() //Oyun başlar başlamaz süre başlatılır
        {
            oyunBaslangic = DateTime.Now;
            oyunSuresi = new Stopwatch();
            oyunSuresi.Start();

            // Rastgele 4 farklı renk seç
            Random rnd = new Random();
            List<string> seciliRenkler = new List<string>();

            while (seciliRenkler.Count < HaneSayisi)
            {
                string rastgeleRenk = MevcutRenkler[rnd.Next(MevcutRenkler.Length)];

                // Tekrar etmeyen renk ekle
                if (!seciliRenkler.Contains(rastgeleRenk))//4 renk girilmiş mi?
                {
                    seciliRenkler.Add(rastgeleRenk);
                }
            }

            GizliRenkKodu = string.Join("", seciliRenkler);
            KalanHak = ToplamHak;

            // Formu temizle
            tbxTahmin.Clear();
            tbxTahmin.MaxLength = HaneSayisi;
            lblkalanhak.Text = $"Kalan Hak: {KalanHak}";
            lblkalanhak.ForeColor = Color.Black;
            lbxSonuc.Items.Clear();

            // Başlangıç mesajları
            lbxSonuc.Items.Add("🎮 RENK TAHMİN OYUNU");
            lbxSonuc.Items.Add("━━━━━━━━━━━━━━━━━━━━");
            lbxSonuc.Items.Add(" K = Kırmızı");
            lbxSonuc.Items.Add(" M = Mavi");
            lbxSonuc.Items.Add(" Y = Yeşil");
            lbxSonuc.Items.Add(" S = Sarı");
            lbxSonuc.Items.Add("━━━━━━━━━━━━━━━━━━━━");
            lbxSonuc.Items.Add("+ = Doğru renk, doğru yer");
            lbxSonuc.Items.Add("- = Doğru renk, yanlış yer");
            lbxSonuc.Items.Add("━━━━━━━━━━━━━━━━━━━━");
            lbxSonuc.Items.Add("");

            tbxTahmin.Focus();

            // Debug için (test ederken görmek isterseniz)
            // MessageBox.Show($"Gizli Kod: {GizliRenkKodu}");
        }
        //Renk butonları (kırmızı mavi yeşil sarı)
        //hepsi click metoduna bağlı

        private void RenkButonu_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null && tbxTahmin.Text.Length < HaneSayisi)
            {
                //butonun text kısmına K M Y VEYA S yazmalısın.
                tbxTahmin.Text += btn.Text;
            }

        }

        private void btnTahminEt_Click(object sender, EventArgs e)
        {
            string tahmin = tbxTahmin.Text.ToUpper().Trim();

            // 4 hane kontrolü
            if (tahmin.Length != HaneSayisi)
            {
                MessageBox.Show($"Lütfen {HaneSayisi} renk seçin!",
                    "Eksik Seçim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Geçersiz harf kontrolü
            foreach (char harf in tahmin)
            {
                if (!MevcutRenkler.Contains(harf.ToString()))
                {
                    MessageBox.Show("Sadece K, M, Y, S harflerini kullanabilirsiniz!",
                        "Geçersiz Renk", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    tbxTahmin.Clear();
                    return;
                }
            }

            // Skor hesaplama
            int artiSayisi = 0;  // Doğru renk + Doğru yer
            int eksiSayisi = 0;  // Doğru renk + Yanlış yer

            bool[] gizliKullanildi = new bool[HaneSayisi];
            bool[] tahminKullanildi = new bool[HaneSayisi];

            // 1. Adım: Tam eşleşmeleri bul (+ puan)
            for (int i = 0; i < HaneSayisi; i++)
            {
                if (tahmin[i] == GizliRenkKodu[i])
                {
                    artiSayisi++;
                    gizliKullanildi[i] = true;
                    tahminKullanildi[i] = true;
                }
            }

            // 2. Adım: Yanlış yerdeki doğru renkleri bul (- puan)
            for (int i = 0; i < HaneSayisi; i++)
            {
                if (!tahminKullanildi[i]) // Henüz eşleşmemiş tahmin
                {
                    for (int j = 0; j < HaneSayisi; j++)
                    {
                        if (!gizliKullanildi[j] && tahmin[i] == GizliRenkKodu[j])
                        {
                            eksiSayisi++;
                            gizliKullanildi[j] = true;
                            break;
                        }
                    }
                }
            }

            // Sonucu listbox'a ekle
            string sonuc = $"{tahmin} → ";

            // + işaretlerini ekle
            for (int i = 0; i < artiSayisi; i++)
                sonuc += "+";

            // - işaretlerini ekle
            for (int i = 0; i < eksiSayisi; i++)
                sonuc += "-";

            // Hiç puan yoksa
            if (artiSayisi == 0 && eksiSayisi == 0)
                sonuc += "✗";

            lbxSonuc.Items.Add(sonuc);

            // KAZANMA KONTROLÜ
            if (artiSayisi == HaneSayisi)
            {
                lbxSonuc.Items.Add("");
                lbxSonuc.Items.Add("TEBRİKLER! ");
                lbxSonuc.Items.Add($"Doğru Kod: {GizliRenkKodu}");
                lbxSonuc.Items.Add($"Tahmin Sayısı: {ToplamHak - KalanHak + 1}");
                 
                //SÜRE HESAPLAMA :
                oyunBitis = DateTime.Now;
                int sureSaniye = (int)(oyunBitis - oyunBaslangic).TotalSeconds;


                oyunSuresi.Stop(); //Saniye cinsinden net süre
                int gecenSure = (int)oyunSuresi.Elapsed.TotalSeconds;

                //Oyuncu adını al OYUN BİTİMİNDE 
                string oyuncuAdi = Interaction.InputBox( 
                "Adınızı girin:",
                "Oyuncu Bilgisi",
                "Oyuncu");

                SkorKaydet(oyuncuAdi, gecenSure);



                MessageBox.Show($"KAZANDINIZ! \n\nDoğru renk kombinasyonunu buldunuz!\n\n" +
                    $"Gizli Kod: {GizliRenkKodu}\n" +
                    $"Kullanılan Tahmin: {ToplamHak - KalanHak + 1}/{ToplamHak}",
                    "KAZANDINIZ!", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult yeniOyun = MessageBox.Show("Yeni oyun oynamak ister misiniz?",
                    "Yeni Oyun", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (yeniOyun == DialogResult.Yes)
                {
                    OyunuBaslat();
                }
                else
                {
                    this.Close();
                }
                return;
            }

            // Hak azalt
            KalanHak--;
            lblkalanhak.Text = $"Kalan Hak: {KalanHak}";

            // Renk uyarısı
            if (KalanHak <= 2)
                lblkalanhak.ForeColor = Color.Red;
            else if (KalanHak <= 5)
                lblkalanhak.ForeColor = Color.Orange;

            // HAK BİTTİ KONTROLÜ
            if (KalanHak <= 0)
            {
                lbxSonuc.Items.Add("");
                lbxSonuc.Items.Add("❌ OYUN BİTTİ ❌");
                lbxSonuc.Items.Add($"Doğru Kod: {GizliRenkKodu}");

                MessageBox.Show($"😔 Maalesef kaybettiniz!\n\n" +
                    $"Doğru renk kombinasyonu: {GizliRenkKodu}\n\n" +
                    $"K=Kırmızı, M=Mavi, Y=Yeşil, S=Sarı",
                    "Oyun Bitti", MessageBoxButtons.OK, MessageBoxIcon.Stop);

                DialogResult yeniOyun = MessageBox.Show("Tekrar denemek ister misiniz?",
                    "Yeni Oyun", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (yeniOyun == DialogResult.Yes)
                {
                    OyunuBaslat();
                }
                else
                {
                    this.Close();
                }
                return;
            }

            // Tahmin kutusunu temizle ve odaklan
            tbxTahmin.Clear();
            tbxTahmin.Focus();
        }
        private void SkorKaydet(string oyuncuAdi, int sureSaniye)
        {
            //Skor = puan değil, süre
            //Daha kısa süre = daha iyi skor
            string connStr = @"Server=DESKTOP-P0M64H3\SQLEXPRESS01;Database=MasterMindGame;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query =
        "INSERT INTO Skorlar (OyuncuAdi, SureSaniye) VALUES (@ad , @sure)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ad", oyuncuAdi);
                cmd.Parameters.AddWithValue("@sure", sureSaniye);

                conn.Open();
                cmd.ExecuteNonQuery();
                conn.Close();
            }
        }
        private DataTable SkorlariGetir()
        {
            DataTable dt = new DataTable();
            string connStr = @"Server=DESKTOP-P0M64H3\SQLEXPRESS01;Database=MasterMindGame;Trusted_Connection=True;";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT OyuncuAdi, SureSaniye, TarihSaat FROM Skorlar ORDER BY SureSaniye ASC";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }
            return dt;
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            tbxTahmin.Clear();
        }

        private void Frmrenktahmin_Load(object sender, EventArgs e)
        {
            dgvSkorlar.DataSource = SkorlariGetir();
        }
    }
}
