using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class UC_Ayarlar : UserControl
    {
        public UC_Ayarlar()
        {
            InitializeComponent();
        }

        private void UC_Ayarlar_Load(object sender, EventArgs e)
        {
            LoadKullaniciBilgileri();
        }

        private void LoadKullaniciBilgileri()
        {
            if (UserSession.CurrentUser == null)
            {
                MessageBox.Show("Oturum bilgisi bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var kullanici = db.Users.Find(UserSession.CurrentUser.UserId);

                    if (kullanici != null)
                    {
                        // Profil bilgilerini doldur
                        txtKullaniciAdi.Text = kullanici.UserName ?? "";
                        txtEmail.Text = kullanici.Email ?? "";

                        // Bilgi panelini doldur
                        lblKullaniciBilgi.Text = $"Kullanıcı: {kullanici.UserName}";
                        lblRolBilgi.Text = $"Rol: {kullanici.Rol}";
                        lblOturumBilgi.Text = $"Son Giriş: {DateTime.Now:dd.MM.yyyy HH:mm}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı bilgileri yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnProfilGuncelle_Click(object sender, EventArgs e)
        {
            if (UserSession.CurrentUser == null)
            {
                MessageBox.Show("Oturum bilgisi bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validasyon
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Email boş bırakılamaz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Geçerli bir email adresi giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var kullanici = db.Users.Find(UserSession.CurrentUser.UserId);

                    if (kullanici != null)
                    {
                        // Email değişti mi kontrol et
                        if (kullanici.Email != txtEmail.Text.Trim())
                        {
                            bool emailKullaniliyorMu = db.Users.Any(u =>
                                u.Email == txtEmail.Text.Trim() && u.UserId != UserSession.CurrentUser.UserId);

                            if (emailKullaniliyorMu)
                            {
                                MessageBox.Show("Bu email adresi başka bir kullanıcı tarafından kullanılıyor!",
                                    "Uyarı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                                txtEmail.Focus();
                                return;
                            }
                        }

                        // Bilgileri güncelle
                        kullanici.UserName = txtKullaniciAdi.Text.Trim();
                        kullanici.Email = txtEmail.Text.Trim();

                        db.SaveChanges();

                        // Session'ı güncelle
                        UserSession.CurrentUser = kullanici;

                        // Bilgi panelini güncelle
                        lblKullaniciBilgi.Text = $"Kullanıcı: {kullanici.UserName}";

                        MessageBox.Show("Profil bilgileriniz başarıyla güncellendi!",
                            "Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Profil güncellenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSifreDegistir_Click(object sender, EventArgs e)
        {
            if (UserSession.CurrentUser == null)
            {
                MessageBox.Show("Oturum bilgisi bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validasyon
            if (string.IsNullOrWhiteSpace(txtEskiSifre.Text))
            {
                MessageBox.Show("Lütfen eski şifrenizi giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEskiSifre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen yeni şifrenizi giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtYeniSifre.Focus();
                return;
            }

            if (txtYeniSifre.Text.Length < 6)
            {
                MessageBox.Show("Yeni şifre en az 6 karakter olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtYeniSifre.Focus();
                return;
            }

            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                MessageBox.Show("Yeni şifreler eşleşmiyor!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtYeniSifreTekrar.Focus();
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var kullanici = db.Users.Find(UserSession.CurrentUser.UserId);

                    if (kullanici != null)
                    {
                        // Eski şifre doğru mu?
                        if (kullanici.Sifre?.Trim() != txtEskiSifre.Text.Trim())
                        {
                            MessageBox.Show("Eski şifre hatalı!",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            txtEskiSifre.Clear();
                            txtEskiSifre.Focus();
                            return;
                        }

                        // Yeni şifre ile eski şifre aynı mı?
                        if (txtEskiSifre.Text == txtYeniSifre.Text)
                        {
                            MessageBox.Show("Yeni şifre eski şifre ile aynı olamaz!",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            txtYeniSifre.Focus();
                            return;
                        }

                        // Şifreyi güncelle
                        kullanici.Sifre = txtYeniSifre.Text.Trim();
                        db.SaveChanges();

                        // Textbox'ları temizle
                        txtEskiSifre.Clear();
                        txtYeniSifre.Clear();
                        txtYeniSifreTekrar.Clear();

                        MessageBox.Show("Şifreniz başarıyla değiştirildi!",
                            "Başarılı",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Şifre değiştirilirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkEskiSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtEskiSifre.PasswordChar = chkEskiSifreGoster.Checked ? '\0' : '●';
        }

        private void chkYeniSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            char passwordChar = chkYeniSifreGoster.Checked ? '\0' : '●';
            txtYeniSifre.PasswordChar = passwordChar;
            txtYeniSifreTekrar.PasswordChar = passwordChar;
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern);
            }
            catch
            {
                return false;
            }
        }
    }
}