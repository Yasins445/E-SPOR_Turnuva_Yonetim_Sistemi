using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Anasayfa : UserControl
    {
        public UC_Anasayfa()
        {
            InitializeComponent();
        }

        private void UC_Anasayfa_Load(object sender, EventArgs e)
        {
            // Kullanıcı adını göster
            string userName = UserSession.CurrentUser?.UserName ?? "Kullanıcı";
            HosgeldinLabel.Text = $"Hoşgeldiniz, {userName}!";

            // Tarih göster
            DateTime now = DateTime.Now;
            CultureInfo trCulture = new CultureInfo("tr-TR");
            TarihLabel.Text = now.ToString("dd MMMM yyyy, dddd", trCulture);

            // Aktif turnuvaları yükle
            LoadAktifTurnuvalar();
        }

        private void LoadAktifTurnuvalar()
        {
            try
            {
                TurnuvaFlowPanel.Controls.Clear();

                using (var db = new TurnuvaDbContext())
                {
                    // Aktif turnuvaları getir
                    var aktifTurnuvalar = db.Turnuvalars
                        .Where(t => t.AktifMi == true)
                        .OrderBy(t => t.BaslangicTarihi)
                        .ToList();

                    if (aktifTurnuvalar.Count == 0)
                    {
                        // Turnuva yoksa mesaj göster
                        Label mesajLabel = new Label
                        {
                            Text = "Şu anda aktif turnuva bulunmamaktadır.",
                            Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                            ForeColor = Color.Gray,
                            AutoSize = true,
                            Padding = new Padding(20)
                        };
                        TurnuvaFlowPanel.Controls.Add(mesajLabel);
                        return;
                    }

                    // Her turnuva için kart oluştur
                    foreach (var turnuva in aktifTurnuvalar)
                    {
                        Panel kartPanel = CreateTurnuvaKart(turnuva);
                        TurnuvaFlowPanel.Controls.Add(kartPanel);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Turnuvalar yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private Panel CreateTurnuvaKart(Turnuvalar turnuva)
        {
            // Ana panel (kart)
            Panel kartPanel = new Panel
            {
                Width = 350,
                Height = 250,
                BackColor = Color.FromArgb(45, 45, 45),
                Margin = new Padding(10),
                Padding = new Padding(20)
            };

            // Turnuva adı
            Label lblAd = new Label
            {
                Text = turnuva.TurnuvaAdi,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Width = 310,
                Height = 40,
                Location = new Point(20, 15),
                TextAlign = ContentAlignment.MiddleLeft
            };

            // Eşleşme türü (oyun adı gibi)
            Label lblEslesmeTuru = new Label
            {
                Text = $"🎮 {turnuva.EslesmeTuru ?? "Belirtilmemiş"}",
                Font = new Font("Segoe UI", 11F, FontStyle.Regular),
                ForeColor = Color.FromArgb(187, 134, 252),
                AutoSize = true,
                Location = new Point(20, 60)
            };

            // Tarih
            Label lblTarih = new Label
            {
                Text = $"📅 {turnuva.BaslangicTarihi?.ToString("dd.MM.yyyy") ?? "?"} - {turnuva.BitisTarihi?.ToString("dd.MM.yyyy") ?? "?"}",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.LightGray,
                AutoSize = true,
                Location = new Point(20, 90)
            };

            // Max takım sayısı
            Label lblTakimSayisi = new Label
            {
                Text = $"👥 Max {turnuva.MaxTakimSayisi} Takım",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.LightGray,
                AutoSize = true,
                Location = new Point(20, 120)
            };

            // Ödül miktarı
            Label lblOdul = new Label
            {
                Text = $"💰 {turnuva.Odul?.ToString("N2") ?? "0.00"} TL",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.Gold,
                AutoSize = true,
                Location = new Point(20, 150)
            };

            // Detay butonu
            Button btnDetay = new Button
            {
                Text = "Detayları Gör",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(142, 68, 173),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Width = 310,
                Height = 40,
                Location = new Point(20, 190),
                Cursor = Cursors.Hand,
                Tag = turnuva
            };
            btnDetay.FlatAppearance.BorderSize = 0;
            btnDetay.Click += BtnDetay_Click;

            // Hover efekti
            btnDetay.MouseEnter += (s, e) => btnDetay.BackColor = Color.FromArgb(155, 89, 182);
            btnDetay.MouseLeave += (s, e) => btnDetay.BackColor = Color.FromArgb(142, 68, 173);

            // Kontrolleri panele ekle
            kartPanel.Controls.Add(lblAd);
            kartPanel.Controls.Add(lblEslesmeTuru);
            kartPanel.Controls.Add(lblTarih);
            kartPanel.Controls.Add(lblTakimSayisi);
            kartPanel.Controls.Add(lblOdul);
            kartPanel.Controls.Add(btnDetay);

            return kartPanel;
        }

        private void BtnDetay_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            Turnuvalar turnuva = (Turnuvalar)btn.Tag;

            string detayMesaj = $"Turnuva: {turnuva.TurnuvaAdi}\n\n" +
                               $"Eşleşme Türü: {turnuva.EslesmeTuru ?? "Belirtilmemiş"}\n" +
                               $"Açıklama: {turnuva.Aciklama ?? "Açıklama yok"}\n\n" +
                               $"Başlangıç: {turnuva.BaslangicTarihi?.ToString("dd.MM.yyyy") ?? "?"}\n" +
                               $"Bitiş: {turnuva.BitisTarihi?.ToString("dd.MM.yyyy") ?? "?"}\n\n" +
                               $"Max Takım Sayısı: {turnuva.MaxTakimSayisi}\n" +
                               $"Ödül: {turnuva.Odul?.ToString("N2") ?? "0.00"} TL\n" +
                               $"Durum: {(turnuva.AktifMi == true ? "Aktif ✅" : "Pasif ❌")}";

            MessageBox.Show(detayMesaj, "Turnuva Detayları", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}