using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Raporlar : UserControl
    {
        public UC_Raporlar()
        {
            InitializeComponent();
        }

        private void UC_Raporlar_Load(object sender, EventArgs e)
        {
            LoadRaporlar();
        }

        private void LoadRaporlar()
        {
            LoadIstatistikler();
            LoadGrafik();
            LoadSonTurnuvalar();
        }

        private void LoadIstatistikler()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    // Toplam Turnuva
                    int toplamTurnuva = db.Turnuvalars.Count();
                    lblToplamTurnuvaDeger.Text = toplamTurnuva.ToString();

                    // Toplam Takım
                    int toplamTakim = db.Takimlars.Count();
                    lblToplamTakimDeger.Text = toplamTakim.ToString();

                    // Aktif Turnuva
                    int aktifTurnuva = db.Turnuvalars.Count(t => t.AktifMi == true);
                    lblAktifTurnuvaDeger.Text = aktifTurnuva.ToString();

                    // Toplam Ödül
                    decimal toplamOdul = db.Turnuvalars.Sum(t => t.Odul) ?? 0;
                    lblToplamOdulDeger.Text = $"{toplamOdul:N0} TL";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"İstatistikler yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadGrafik()
        {
            try
            {
                chartTurnuvalar.Series.Clear();
                chartTurnuvalar.Titles.Clear();

                using (var db = new TurnuvaDbContext())
                {
                    // Son 6 ayın turnuva sayılarını al
                    var bugun = DateTime.Now;
                    var altıAyOnce = bugun.AddMonths(-6);

                    var aylikVeriler = db.Turnuvalars
                        .Where(t => t.BaslangicTarihi.HasValue)
                        .AsEnumerable()
                        .Where(t => t.BaslangicTarihi.Value.ToDateTime(TimeOnly.MinValue) >= altıAyOnce)
                        .GroupBy(t => new
                        {
                            Yil = t.BaslangicTarihi.Value.Year,
                            Ay = t.BaslangicTarihi.Value.Month
                        })
                        .Select(g => new
                        {
                            AyYil = $"{g.Key.Ay:00}/{g.Key.Yil}",
                            Sayi = g.Count()
                        })
                        .OrderBy(x => x.AyYil)
                        .ToList();

                    // Seri oluştur
                    Series series = new Series("Turnuva Sayısı")
                    {
                        ChartType = SeriesChartType.Column,
                        Color = Color.FromArgb(142, 68, 173),
                        BorderWidth = 2
                    };

                    foreach (var veri in aylikVeriler)
                    {
                        series.Points.AddXY(veri.AyYil, veri.Sayi);
                    }

                    chartTurnuvalar.Series.Add(series);

                    // Chart ayarları
                    chartTurnuvalar.ChartAreas[0].AxisX.LabelStyle.ForeColor = Color.White;
                    chartTurnuvalar.ChartAreas[0].AxisY.LabelStyle.ForeColor = Color.White;
                    chartTurnuvalar.ChartAreas[0].AxisX.LineColor = Color.Gray;
                    chartTurnuvalar.ChartAreas[0].AxisY.LineColor = Color.Gray;
                    chartTurnuvalar.ChartAreas[0].AxisX.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
                    chartTurnuvalar.ChartAreas[0].AxisY.MajorGrid.LineColor = Color.FromArgb(60, 60, 60);
                    chartTurnuvalar.ChartAreas[0].AxisX.Title = "Ay/Yıl";
                    chartTurnuvalar.ChartAreas[0].AxisY.Title = "Turnuva Sayısı";
                    chartTurnuvalar.ChartAreas[0].AxisX.TitleForeColor = Color.White;
                    chartTurnuvalar.ChartAreas[0].AxisY.TitleForeColor = Color.White;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Grafik yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadSonTurnuvalar()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var sonTurnuvalar = db.Turnuvalars
                        .OrderByDescending(t => t.BaslangicTarihi)
                        .Take(10)
                        .Select(t => new
                        {
                            TurnuvaAdı = t.TurnuvaAdi,
                            Başlangıç = t.BaslangicTarihi,
                            Bitiş = t.BitisTarihi,
                            Ödül = t.Odul,
                            Durum = t.AktifMi == true ? "Aktif ✅" : "Bitti ❌"
                        })
                        .ToList();

                    dgvSonTurnuvalar.DataSource = sonTurnuvalar;

                    // DataGridView stil ayarları
                    dgvSonTurnuvalar.EnableHeadersVisualStyles = false;
                    dgvSonTurnuvalar.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(142, 68, 173);
                    dgvSonTurnuvalar.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgvSonTurnuvalar.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgvSonTurnuvalar.DefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                    dgvSonTurnuvalar.DefaultCellStyle.ForeColor = Color.White;
                    dgvSonTurnuvalar.DefaultCellStyle.SelectionBackColor = Color.FromArgb(100, 100, 100);
                    dgvSonTurnuvalar.GridColor = Color.FromArgb(80, 80, 80);
                    dgvSonTurnuvalar.RowTemplate.Height = 30;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Son turnuvalar yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadRaporlar();
            MessageBox.Show("Raporlar yenilendi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRaporAl_Click(object sender, EventArgs e)
        {
            try
            {
                // Excel raporu oluştur
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel Dosyası (*.csv)|*.csv",
                    FileName = $"Turnuva_Raporu_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    Title = "Raporu Kaydet"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    using (var db = new TurnuvaDbContext())
                    {
                        var tumTurnuvalar = db.Turnuvalars
                            .OrderByDescending(t => t.BaslangicTarihi)
                            .ToList();

                        using (var writer = new System.IO.StreamWriter(saveDialog.FileName, false, System.Text.Encoding.UTF8))
                        {
                            // Başlıklar
                            writer.WriteLine("Turnuva Adı;Başlangıç Tarihi;Bitiş Tarihi;Max Takım;Ödül;Eşleşme Türü;Durum");

                            // Veriler
                            foreach (var t in tumTurnuvalar)
                            {
                                writer.WriteLine($"{t.TurnuvaAdi};{t.BaslangicTarihi};{t.BitisTarihi};{t.MaxTakimSayisi};{t.Odul};{t.EslesmeTuru};{(t.AktifMi == true ? "Aktif" : "Pasif")}");
                            }
                        }

                        MessageBox.Show($"Rapor başarıyla kaydedildi!\n\n{saveDialog.FileName}",
                            "Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Dosyayı aç
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = saveDialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Rapor oluşturulurken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}