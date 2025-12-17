using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Takımlar : UserControl
    {
        public UC_Takımlar()
        {
            InitializeComponent();
        }


    private void UC_Takımlar_Load(object sender, EventArgs e)
        {
            LoadTakimlar();
        }

        private void LoadTakimlar()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var query = db.Takimlars.AsQueryable();

                    // Arama filtresi
                    string aramaMetni = txtAra.Text.Trim();
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        query = query.Where(t => t.TakimAdi.Contains(aramaMetni));
                    }

                    // *** EN KRİTİK NOKTA: AsEnumerable() ***
                    var takimlar = query
                        .AsEnumerable() // SQL tarafında bölme yapılmasını engeller
                        .OrderBy(t => t.TakimAdi)
                        .Select(t => new
                        {
                            t.TakimId,
                            TakımAdı = t.TakimAdi,
                            KuruluşTarihi = t.KurulusTarihi,
                            ToplamÖdül = t.ToplamOdul,
                            MacSayısı = t.KatildigiMacSayisi ?? 0,
                            Kazanılan = t.KazandigiMacSayisi ?? 0,

                            // 0'a bölme hatasını %100 engelleyen güvenli hesaplama
                            KazanmaOranı = (t.KatildigiMacSayisi ?? 0) > 0
                                ? $"{((double)(t.KazandigiMacSayisi ?? 0) / (t.KatildigiMacSayisi ?? 1) * 100):F1}%"
                                : "0%"
                        })
                        .ToList();

                    TakimDataGridView.DataSource = takimlar;

                    // Id gizleme
                    if (TakimDataGridView.Columns["TakimId"] != null)
                        TakimDataGridView.Columns["TakimId"].Visible = false;

                    // Satır boyu
                    TakimDataGridView.RowTemplate.Height = 35;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Takımlar yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        private void btnYeniEkle_Click(object sender, EventArgs e)
        {
            FormTakimEkle formEkle = new FormTakimEkle();
            if (formEkle.ShowDialog() == DialogResult.OK)
            {
                LoadTakimlar();
                MessageBox.Show("Takım başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (TakimDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek için bir takım seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int takimId = Convert.ToInt32(TakimDataGridView.SelectedRows[0].Cells["TakimId"].Value);

            FormTakimEkle formDuzenle = new FormTakimEkle(takimId);
            if (formDuzenle.ShowDialog() == DialogResult.OK)
            {
                LoadTakimlar();
                MessageBox.Show("Takım başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (TakimDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir takım seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string takimAdi = TakimDataGridView.SelectedRows[0].Cells["TakımAdı"].Value.ToString()!;
            int takimId = Convert.ToInt32(TakimDataGridView.SelectedRows[0].Cells["TakimId"].Value);

            DialogResult result = MessageBox.Show(
                $"'{takimAdi}' takımını silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                "Takım Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TurnuvaDbContext())
                    {
                        var takim = db.Takimlars.Find(takimId);
                        if (takim != null)
                        {
                            db.Takimlars.Remove(takim);
                            db.SaveChanges();

                            LoadTakimlar();
                            MessageBox.Show("Takım başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Takım silinirken hata oluştu:\n{ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadTakimlar();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            LoadTakimlar();
        }
    }


}
