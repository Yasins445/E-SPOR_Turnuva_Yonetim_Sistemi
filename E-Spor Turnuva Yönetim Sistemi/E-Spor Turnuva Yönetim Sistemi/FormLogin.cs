using E_Spor_Turnuva_Yönetim_Sistemi.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void GirisButon_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = KullaniciAdiTextBox.Text.Trim();
            string sifre = SifreTextBox.Text.Trim();

            // Boş alan kontrolü
            if (string.IsNullOrWhiteSpace(kullaniciAdi))
            {
                MessageBox.Show("Lütfen kullanıcı adınızı giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                KullaniciAdiTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen şifrenizi giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                SifreTextBox.Focus();
                return;
            }

            // Giriş butonunu devre dışı bırak (çift tıklama önleme)
            GirisButon.Enabled = false;
            GirisButon.Text = "Kontrol Ediliyor...";

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    // Veritabanındaki tüm kullanıcıları memory'e al
                    var kullanicilar = db.Users.AsEnumerable();

                    // C# tarafında Trim ve Equals kullanarak karşılaştır
                    var kullanici = kullanicilar
                        .FirstOrDefault(u =>
                            string.Equals(u.UserName?.Trim(), kullaniciAdi, StringComparison.OrdinalIgnoreCase) &&
                            string.Equals(u.Sifre?.Trim(), sifre, StringComparison.Ordinal));

                    if (kullanici != null)
                    {
                        // Rol kontrolü - Sadece Admin girişine izin ver
                        if (string.Equals(kullanici.Rol?.Trim(), "Admin", StringComparison.OrdinalIgnoreCase))
                        {
                            // *** OTURUM BİLGİSİNİ UserSession'A KAYDET ***
                            UserSession.CurrentUser = kullanici;

                            // Giriş başarılı
                            MessageBox.Show($"Hoş geldiniz {kullanici.UserName}!",
                                "Giriş Başarılı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            // Ana forma geç
                            FormMain mainForm = new FormMain();
                            mainForm.Show();

                            // Login formunu gizle
                            this.Hide();
                        }
                        else
                        {
                            // Kullanıcı admin değil
                            MessageBox.Show("Bu sisteme sadece Admin kullanıcıları giriş yapabilir!\n\n" +
                                          $"Sizin rolünüz: {kullanici.Rol}\n\n" +
                                          "Kaptan ve Oyuncu kullanıcıları bu panele erişemez.",
                                "Yetki Hatası",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            // Formu temizle
                            SifreTextBox.Clear();
                            KullaniciAdiTextBox.Focus();
                        }
                    }
                    else
                    {
                        // Giriş başarısız
                        MessageBox.Show("Kullanıcı adı veya şifre hatalı!",
                            "Giriş Başarısız",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        // Şifreyi temizle
                        SifreTextBox.Clear();
                        SifreTextBox.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Veritabanı bağlantı hatası:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Butonu tekrar aktif et
                GirisButon.Enabled = true;
                GirisButon.Text = "GİRİŞ YAP";
            }
        }

        private void GirisBaslik_Click(object sender, EventArgs e)
        {

        }
    }
}