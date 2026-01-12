using hafıza.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace hafıza
{
    public class Form1 : Form
    {
        List<Button> kartlar = new List<Button>();
        List<int> kartDegerleri = new List<int>();

        //Resimleri tutacak liste
        private List<Image> resimler = new List<Image>();

        Button ilkKart = null;
        Button ikinciKart = null;
        int oyuncu1Puan = 0;
        int oyuncu2Puan = 0;
        int sira = 1;

        Timer beklemeTimer = new Timer();

        Label lblOyuncu1;
        Label lblOyuncu2;
        Label lblSira;
        const int cols = 8;
        const int rows = 5;

        public Form1()
        {
            this.Text = "Hafıza Oyunu";
            this.ClientSize = new Size(1000, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(255, 243, 230);

            InitializeGameUI();
            this.Load += Form1_Load;
        }

        private void InitializeGameUI()
        {
            // Sol tarafta puan ve sıra labelları
            lblOyuncu1 = new Label
            {
                Location = new Point(20, 20),
                Size = new Size(140, 30),
                Text = "Oyuncu1: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.LemonChiffon,
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblOyuncu1);

            lblOyuncu2 = new Label
            {
                Location = new Point(20, 60),
                Size = new Size(140, 30),
                Text = "Oyuncu2: 0",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.LemonChiffon,
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblOyuncu2);

            lblSira = new Label
            {
                Location = new Point(20, 100),
                Size = new Size(140, 30),
                Text = "Sıra: Oyuncu 1",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                BackColor = Color.LemonChiffon,
                TextAlign = ContentAlignment.MiddleLeft
            };
            this.Controls.Add(lblSira);

            // Kartları oluşturuyoruz
            int startX = 200;
            int startY = 20;
            int btnSize = 70;
            int gap = 20;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Button b = new Button();
                    b.Size = new Size(btnSize, btnSize);
                    b.Location = new Point(startX + c * (btnSize + gap), startY + r * (btnSize + gap));
                    b.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    b.Tag = "kart";
                    b.Text = "";
                    b.BackColor = Color.LemonChiffon;
                    b.Enabled = false;
                    b.TextAlign = ContentAlignment.MiddleCenter;
                    b.FlatStyle = FlatStyle.Standard;
                    b.TabStop = false;

                    b.Click += Kart_Click;
                    this.Controls.Add(b);
                    kartlar.Add(b);
                }
            }

            // Timer ayarları
            // Kartların kısa süre açık kalması için 1 saniye 
            beklemeTimer.Interval = 1000;
            beklemeTimer.Tick += BeklemeTimer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Kaynaklardan resimleri listeye yüklüyoruz
            resimler.Clear();
            resimler.Add(Resources._1);
            resimler.Add(Resources._2);
            resimler.Add(Resources._3);
            resimler.Add(Resources._4);
            resimler.Add(Resources._5);
            resimler.Add(Resources._6);
            resimler.Add(Resources._7);
            resimler.Add(Resources._8);
            resimler.Add(Resources._9);
            resimler.Add(Resources._10);
            resimler.Add(Resources._11);
            resimler.Add(Resources._12);
            resimler.Add(Resources._13);
            resimler.Add(Resources._14);
            resimler.Add(Resources._15);
            resimler.Add(Resources._16);
            resimler.Add(Resources._17);
            resimler.Add(Resources._18);
            resimler.Add(Resources._19);
            resimler.Add(Resources._20);

            // kartları çift haline getiriyoruz
            kartDegerleri.Clear();
            for (int i = 1; i <= 20; i++)
            {
                kartDegerleri.Add(i);
                kartDegerleri.Add(i);
            }

            // karıştırıyoruz
            Random rnd = new Random();
            kartDegerleri = kartDegerleri.OrderBy(x => rnd.Next()).ToList();

            
            for (int i = 0; i < kartlar.Count; i++)
            {
                int degerIndex = kartDegerleri[i] - 1;

                // Resim butona tam sığsın diye BackgroundImage kullanıyoruz
                kartlar[i].BackgroundImage = resimler[degerIndex];

                // Resmin butona tam sığmasını sağlıyoruz
                kartlar[i].BackgroundImageLayout = ImageLayout.Stretch;

                // Eşleştirme kontrolü için kartın sayı değerini Tag özelliğine saklıyoruz
                kartlar[i].Tag = kartDegerleri[i];
                kartlar[i].Enabled = false;
            }

            Timer acilisTimer = new Timer();
            acilisTimer.Interval = 5000;
            acilisTimer.Tick += (s, ev) =>
            {
                foreach (var b in kartlar)
                {
                    // BackgroundImage'i kaldırıyoruz
                    b.BackgroundImage = null;
                    b.Enabled = true;
                }
                acilisTimer.Stop();
            };
            acilisTimer.Start();
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            Button tiklanan = (Button)sender;
            int index = kartlar.IndexOf(tiklanan);
            if (index < 0) return;

            int kartDegeri = kartDegerleri[index];

            // Resmi göster
            int degerIndex = kartDegeri - 1;

            // Resim butona tam sığsın diye BackgroundImage kullanıldı
            tiklanan.BackgroundImage = resimler[degerIndex];
            tiklanan.BackgroundImageLayout = ImageLayout.Stretch;

            // Kartın değerini Tag özelliğinde tutar
            tiklanan.Tag = kartDegeri;

            tiklanan.Enabled = false;

            if (ilkKart == null)
            {
                ilkKart = tiklanan;
            }
            else
            {
                ikinciKart = tiklanan;
                // İkinci seçildi, 1 saniye bekleme başlat
                beklemeTimer.Start();
            }
        }

        private void BeklemeTimer_Tick(object sender, EventArgs e)
        {
            beklemeTimer.Stop();

            if (ilkKart == null || ikinciKart == null) return;

            // Eşleşme kontrolünü Tag'deki sayı değeri ile yapıyoruz
            if (ilkKart.Tag.ToString() == ikinciKart.Tag.ToString())
            {
                // Eşleşti
                ilkKart.Visible = false;
                ikinciKart.Visible = false;

                if (sira == 1)
                {
                    oyuncu1Puan++;
                    lblOyuncu1.Text = "Oyuncu1: " + oyuncu1Puan;
                }
                else
                {
                    oyuncu2Puan++;
                    lblOyuncu2.Text = "Oyuncu2: " + oyuncu2Puan;
                }

                // Aynı oyuncu devam eder
            }
            else
            {
                // Eşleşmedi
                // BackgroundImage'i kapat
                ilkKart.BackgroundImage = null;
                ikinciKart.BackgroundImage = null;

                ilkKart.Enabled = true;
                ikinciKart.Enabled = true;

                sira = (sira == 1) ? 2 : 1;
                lblSira.Text = "Sıra: Oyuncu " + sira;
            }

            ilkKart = null;
            ikinciKart = null;

            // Oyun bitti mi kontrolü
            bool tumKapandi = kartlar.All(k => !k.Visible);
            if (tumKapandi || oyuncu1Puan == 11 || oyuncu2Puan == 11)
            {
                string kazanan;
                if (oyuncu1Puan == oyuncu2Puan)
                    kazanan = "Berabere";
                else
                    kazanan = oyuncu1Puan > oyuncu2Puan ? "Oyuncu 1" : "Oyuncu 2";

                MessageBox.Show($"Oyun bitti! Kazanan: {kazanan}");
            }
        }
      

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(558, 470);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            this.ResumeLayout(false);

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
