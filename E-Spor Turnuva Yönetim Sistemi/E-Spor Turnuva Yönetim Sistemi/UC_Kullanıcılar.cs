using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Kullanıcılar : UserControl
    {
        public UC_Kullanıcılar()
        {
            InitializeComponent();
        }

        private void UC_Kullanıcılar_Load(object sender, EventArgs e)
        {
            cmbRolFiltre.SelectedIndex = 0; // "Tümü" seç
            LoadKullanicilar();
        }

        private void LoadKullanicilar()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var query = db.Users.AsQueryable();

                    // Rol filtresi
                    if (cmbRolFiltre.SelectedIndex > 0)
                    {
                        string secilenRol = cmbRolFiltre.SelectedItem.ToString();
                        query = query.Where(u => u.Rol == secilenRol);
                    }

                    // Arama filtresi
                    string aramaMetni = txtAra.Text.Trim();
                    if (!string.IsNullOrEmpty(aramaMetni))
                    {
                        query = query.Where(u => u.UserName.Contains(aramaMetni) || u.Email.Contains(aramaMetni));
                    }

                    var kullanicilar = query
                        .OrderBy(u => u.UserName)
                        .Select(u => new
                        {
                            u.UserId,
                            KullanıcıAdı = u.UserName,
                            Email = u.Email,
                            Rol = u.Rol,
                            // Şifreyi gösterme (güvenlik)
                        })
                        .ToList();

                    KullaniciDataGridView.DataSource = kullanicilar;

                    // UserId kolonunu gizle
                    if (KullaniciDataGridView.Columns["UserId"] != null)
                    {
                        KullaniciDataGridView.Columns["UserId"].Visible = false;
                    }

                    // Satır yüksekliğini ayarla
                    KullaniciDataGridView.RowTemplate.Height = 35;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcılar yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnYeniEkle_Click(object sender, EventArgs e)
        {
            FormKullaniciEkle formEkle = new FormKullaniciEkle();
            if (formEkle.ShowDialog() == DialogResult.OK)
            {
                LoadKullanicilar();
                MessageBox.Show("Kullanıcı başarıyla eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (KullaniciDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlemek için bir kullanıcı seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int userId = Convert.ToInt32(KullaniciDataGridView.SelectedRows[0].Cells["UserId"].Value);

            FormKullaniciEkle formDuzenle = new FormKullaniciEkle(userId);
            if (formDuzenle.ShowDialog() == DialogResult.OK)
            {
                LoadKullanicilar();
                MessageBox.Show("Kullanıcı başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (KullaniciDataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir kullanıcı seçin!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string kullaniciAdi = KullaniciDataGridView.SelectedRows[0].Cells["KullanıcıAdı"].Value.ToString();
            int userId = Convert.ToInt32(KullaniciDataGridView.SelectedRows[0].Cells["UserId"].Value);

            // Kendi hesabını silmeye çalışıyorsa engelle
            if (UserSession.CurrentUser != null && UserSession.CurrentUser.UserId == userId)
            {
                MessageBox.Show("Kendi hesabınızı silemezsiniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"'{kullaniciAdi}' kullanıcısını silmek istediğinize emin misiniz?\n\nBu işlem geri alınamaz!",
                "Kullanıcı Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    using (var db = new TurnuvaDbContext())
                    {
                        var kullanici = db.Users.Find(userId);
                        if (kullanici != null)
                        {
                            db.Users.Remove(kullanici);
                            db.SaveChanges();

                            LoadKullanicilar();
                            MessageBox.Show("Kullanıcı başarıyla silindi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Kullanıcı silinirken hata oluştu:\n{ex.Message}",
                        "Hata",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            LoadKullanicilar();
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            LoadKullanicilar();
        }

        private void cmbRolFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadKullanicilar();
        }
    }
}