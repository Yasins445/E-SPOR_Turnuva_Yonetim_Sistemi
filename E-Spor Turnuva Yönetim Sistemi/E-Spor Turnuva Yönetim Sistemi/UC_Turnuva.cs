using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Turnuva : UserControl
    {
        public UC_Turnuva()
        {
            InitializeComponent();
        }

        private void UC_Turnuva_Load(object sender, EventArgs e)
        {
            LoadTurnuvalar();
        }

        private void LoadTurnuvalar()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var query = db.Turnuvalars.AsQueryable();

                    // Sadece aktif checkbox kontrolü
                    if (chkSadeceAktif.Checked)
                    {
                        query = query.Where(t => t.AktifMi == true);
                    }

                    // Arama filtresi
                    string aramaMetni = txtAra.Text.Trim();
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        query = query.Where(t => t.TurnuvaAdi.Contains(aramaMetni));
                    }

                    var turnuvalar = query
                        .OrderByDescending(t => t.AktifMi)
                        .ThenByDescending(t => t.BaslangicTarihi)
                        .Select(t => new
                        {
                            t.TurnuvaId,
                            TurnuvaAdı = t.TurnuvaAdi,
                            Başlangıç = t.BaslangicTarihi,
                            Bitiş = t.BitisTarihi,
                            MaxTakım = t.MaxTakimSayisi,
                            Ödül = t.Odul,
                            EşleşmeTürü = t.EslesmeTuru,
                            Durum = t.AktifMi == true ? "Aktif ✅" : "Pasif ❌",
                            t.Aciklama
                        })
                        .ToList();

                    TurnuvaDataGridView.DataSource = turnuvalar;

                    // TurnuvaId kolonunu gizle
                    if (TurnuvaDataGridView.Columns["TurnuvaId"] != null)
                    {
                        TurnuvaDataGridView.Columns["TurnuvaId"].Visible = false;
                    }

                    // Açıklama kolonunu gizle (çok uzun olabilir)
                    if (TurnuvaDataGridView.Columns["Aciklama"] != null)
                    {
                        TurnuvaDataGridView.Columns["Aciklama"].Visible = false;
                    }

                    // Satır yüksekliğini ayarla
                    TurnuvaDataGridView.RowTemplate.Height = 35;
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

        private void btnYeniEkle_Click(object sender, EventArgs e)
        {
            // Yeni turnuva ekleme formu aç
            FormTurnuvaEkle formEkle = new FormTurnuvaEkle();
            if (formEkle.ShowDialog() == DialogResult.OK)
            {
                LoadTurnuvalar();
                MessageBox.Show("Turnuva başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (TurnuvaDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek için bir turnuva seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int turnuvaId = Convert.ToInt32(TurnuvaDataGridView.SelectedRows[0].Cells["TurnuvaId"].Value);

            FormTurnuvaEkle formDuzenle = new FormTurnuvaEkle(turnuvaId);
            if (formDuzenle.ShowDialog() == DialogResult.OK)
            {
                LoadTurnuvalar();
                MessageBox.Show("Turnuva başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (TurnuvaDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir turnuva seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string turnuvaAdi = TurnuvaDataGridView.SelectedRows[0].Cells["TurnuvaAdı"].Value.ToString();
            int turnuvaId = Convert.ToInt32(TurnuvaDataGridView.SelectedRows[0].Cells["TurnuvaId"].Value);

            DialogResult result = MessageBox.Show(
                $"'{turnuvaAdi}' turnuvasını silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                "Turnuva Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TurnuvaDbContext())
                    {
                        var turnuva = db.Turnuvalars.Find(turnuvaId);
                        if (turnuva != null)
                        {
                            db.Turnuvalars.Remove(turnuva);
                            db.SaveChanges();

                            LoadTurnuvalar();
                            MessageBox.Show("Turnuva başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Turnuva silinirken hata oluştu:\n{ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadTurnuvalar();
        }
        private void btnAgac_Click(object sender, EventArgs e)
        {
            if (TurnuvaDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen turnuva ağacını görmek için bir turnuva seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int turnuvaId = Convert.ToInt32(TurnuvaDataGridView.SelectedRows[0].Cells["TurnuvaId"].Value);

            FormTurnuvaAgac formAgac = new FormTurnuvaAgac(turnuvaId);
            formAgac.ShowDialog();
        }


        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            LoadTurnuvalar();
        }

        private void chkSadeceAktif_CheckedChanged(object sender, EventArgs e)
        {
            LoadTurnuvalar();
        }

    }
}