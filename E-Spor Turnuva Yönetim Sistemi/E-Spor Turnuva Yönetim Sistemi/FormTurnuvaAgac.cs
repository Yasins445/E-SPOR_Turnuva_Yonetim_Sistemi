using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormTurnuvaAgac : Form
    {
        private int _turnuvaId;
        private Turnuvalar? _turnuva;
        private List<Takimlar> _takimlar = new List<Takimlar>();

        // Renk paleti
        private Color takimRenk1 = Color.FromArgb(52, 152, 219);  // Mavi
        private Color takimRenk2 = Color.FromArgb(231, 76, 60);   // Kırmızı
        private Color finalistRenk = Color.FromArgb(241, 196, 15); // Sarı
        private Color kazananRenk = Color.FromArgb(46, 204, 113);  // Yeşil
        private Color bosRenk = Color.FromArgb(189, 195, 199);     // Gri

        public FormTurnuvaAgac(int turnuvaId)
        {
            InitializeComponent();
            _turnuvaId = turnuvaId;
        }

        private void FormTurnuvaAgac_Load(object sender, EventArgs e)
        {
            LoadTurnuvaBilgileri();
            CizTurnuvaAgaci();
        }

        private void LoadTurnuvaBilgileri()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    _turnuva = db.Turnuvalars.Find(_turnuvaId);

                    if (_turnuva != null)
                    {
                        lblTurnuvaAdi.Text = $"🏆 {_turnuva.TurnuvaAdi} - Turnuva Ağacı";

                        // Turnuvaya katılan takımları getir
                        _takimlar = db.TakimTurnuvalars
                            .Where(tt => tt.TurnuvaId == _turnuvaId)
                            .Select(tt => tt.Takim)
                            .ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Turnuva bilgileri yüklenirken hata: {ex.Message}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CizTurnuvaAgaci()
        {
            panelAgac.Controls.Clear();

            if (_takimlar.Count == 0)
            {
                Label lblMesaj = new Label
                {
                    Text = "Bu turnuvaya henüz takım kaydedilmemiş!",
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.Gray,
                    AutoSize = true,
                    Location = new Point(50, 50)
                };
                panelAgac.Controls.Add(lblMesaj);
                return;
            }

            // Takım sayısını 2'nin kuvveti olarak ayarla (8, 16, 32, vs.)
            int takimSayisi = _takimlar.Count;
            int turSayisi = (int)Math.Ceiling(Math.Log(takimSayisi, 2));
            int maxTakim = (int)Math.Pow(2, turSayisi);

            // Eksik takımlar için boş slot ekle
            while (_takimlar.Count < maxTakim)
            {
                _takimlar.Add(null!); // Boş slot
            }

            // Panel boyutunu ayarla
            int genislik = 300 * (turSayisi + 2); // Her tur için 300px
            int yukseklik = 150 * maxTakim / 2;    // Yeterli yükseklik
            panelAgac.AutoScrollMinSize = new Size(genislik, yukseklik);

            // Turnuva ağacını çiz
            CizTur(0, 0, maxTakim, _takimlar, 50, 50);
        }

        private void CizTur(int tur, int baslamaIndeksi, int takimSayisi, List<Takimlar> takimlar, int x, int y)
        {
            if (takimSayisi == 1)
            {
                // Final - Kazanan
                if (baslamaIndeksi < takimlar.Count && takimlar[baslamaIndeksi] != null)
                {
                    CizTakimKutusu(x, y, takimlar[baslamaIndeksi], kazananRenk, "🏆 Şampiyon");
                }
                return;
            }

            int eslesmeYuksekligi = 150;
            int turGenisligi = 300;
            int kutuYuksekligi = 60;

            for (int i = 0; i < takimSayisi / 2; i++)
            {
                int takim1Index = baslamaIndeksi + i * 2;
                int takim2Index = baslamaIndeksi + i * 2 + 1;

                int y1 = y + (i * eslesmeYuksekligi * 2);
                int y2 = y1 + eslesmeYuksekligi;
                int ortaY = (y1 + y2) / 2 + kutuYuksekligi / 2;

                // Takım 1
                if (takim1Index < takimlar.Count)
                {
                    Takimlar takim1 = takimlar[takim1Index];
                    if (takim1 != null)
                    {
                        CizTakimKutusu(x, y1, takim1, takimRenk1, null);
                    }
                    else
                    {
                        CizBosTakimKutusu(x, y1, "Boş");
                    }
                }

                // Takım 2
                if (takim2Index < takimlar.Count)
                {
                    Takimlar takim2 = takimlar[takim2Index];
                    if (takim2 != null)
                    {
                        CizTakimKutusu(x, y2, takim2, takimRenk2, null);
                    }
                    else
                    {
                        CizBosTakimKutusu(x, y2, "Boş");
                    }
                }

                // Bağlantı çizgileri
                CizBaglanti(x + 250, y1 + kutuYuksekligi / 2, x + 250, y2 + kutuYuksekligi / 2, ortaY, x + turGenisligi);
            }

            // Bir sonraki tur (kazananlar)
            List<Takimlar> kazananlar = new List<Takimlar>();
            for (int i = 0; i < takimSayisi / 2; i++)
            {
                int takim1Index = baslamaIndeksi + i * 2;
                if (takim1Index < takimlar.Count && takimlar[takim1Index] != null)
                {
                    kazananlar.Add(takimlar[takim1Index]); // Şimdilik ilk takımı kazanan olarak al
                }
                else
                {
                    kazananlar.Add(null!);
                }
            }

            CizTur(tur + 1, 0, takimSayisi / 2, kazananlar, x + turGenisligi, y + eslesmeYuksekligi / 2);
        }

        private void CizTakimKutusu(int x, int y, Takimlar takim, Color renk, string? ekstraText)
        {
            Panel kutu = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(250, 60),
                BackColor = renk,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTakim = new Label
            {
                Text = takim.TakimAdi,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = false,
                Size = new Size(230, 30),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleLeft
            };

            if (!string.IsNullOrEmpty(ekstraText))
            {
                Label lblEkstra = new Label
                {
                    Text = ekstraText,
                    Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                    ForeColor = Color.White,
                    AutoSize = false,
                    Size = new Size(230, 20),
                    Location = new Point(10, 35),
                    TextAlign = ContentAlignment.MiddleLeft
                };
                kutu.Controls.Add(lblEkstra);
            }

            kutu.Controls.Add(lblTakim);
            panelAgac.Controls.Add(kutu);
        }

        private void CizBosTakimKutusu(int x, int y, string text)
        {
            Panel kutu = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(250, 60),
                BackColor = bosRenk,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lbl = new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                ForeColor = Color.DarkGray,
                AutoSize = false,
                Size = new Size(230, 40),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            kutu.Controls.Add(lbl);
            panelAgac.Controls.Add(kutu);
        }

        private void CizBaglanti(int x1, int y1, int x2, int y2, int ortaY, int sonX)
        {
            // Dikey çizgi (takımlar arası)
            Panel dikeyCizgi = new Panel
            {
                Location = new Point(x1, Math.Min(y1, y2)),
                Size = new Size(3, Math.Abs(y2 - y1)),
                BackColor = Color.Gray
            };
            panelAgac.Controls.Add(dikeyCizgi);

            // Yatay çizgi (ortadan sonraki tura)
            Panel yatayCizgi = new Panel
            {
                Location = new Point(x1, ortaY - 1),
                Size = new Size(sonX - x1, 3),
                BackColor = Color.Gray
            };
            panelAgac.Controls.Add(yatayCizgi);
        }

        private void panelAgac_Paint(object sender, PaintEventArgs e)
        {
            // Gerekirse özel çizim yapılabilir
        }

        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}