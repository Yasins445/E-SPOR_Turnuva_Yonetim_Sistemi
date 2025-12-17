using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormKullaniciEkle : Form
    {
        private int? _userId = null;
        private bool _duzenlemeModu = false;

        // Yeni kullanıcı eklemek için constructor
        public FormKullaniciEkle()
        {
            InitializeComponent();
            _duzenlemeModu = false;
            lblBaslik.Text = "Yeni Kullanıcı Ekle";
            this.Text = "Yeni Kullanıcı Ekle";
        }

        // Mevcut kullanıcıyı düzenlemek için constructor
        public FormKullaniciEkle(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _duzenlemeModu = true;
            lblBaslik.Text = "Kullanıcı Düzenle";
            this.Text = "Kullanıcı Düzenle";
        }

        private void FormKullaniciEkle_Load(object sender, EventArgs e)
        {
            // Rol combobox'ını varsayılan seçili yap
            if (cmbRol.Items.Count > 0)
            {
                cmbRol.SelectedIndex = 1; // "Oyuncu" varsayılan
            }

            // Düzenleme modunda ise verileri yükle
            if (_duzenlemeModu && _userId.HasValue)
            {
                LoadKullaniciData();
            }
        }

        private void LoadKullaniciData()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var kullanici = db.Users.Find(_userId.Value);

                    if (kullanici != null)
                    {
                        txtKullaniciAdi.Text = kullanici.UserName;
                        txtEmail.Text = kullanici.Email;
                        txtSifre.Text = kullanici.Sifre;

                        int index = cmbRol.FindStringExact(kullanici.Rol);
                        if (index != -1)
                            cmbRol.SelectedIndex = index;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı verileri yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adını giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtKullaniciAdi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Lütfen email adresini giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Email formatı kontrolü
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Lütfen geçerli bir email adresi giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen şifre giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSifre.Focus();
                return;
            }

            if (txtSifre.Text.Length < 6)
            {
                MessageBox.Show("Şifre en az 6 karakter olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtSifre.Focus();
                return;
            }

            if (cmbRol.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen rol seçiniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbRol.Focus();
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    User kullanici;

                    if (_duzenlemeModu && _userId.HasValue)
                    {
                        // Güncelleme
                        kullanici = db.Users.Find(_userId.Value);
                        if (kullanici == null)
                        {
                            MessageBox.Show("Kullanıcı bulunamadı!",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }

                        // Email değişti mi kontrol et (başka biri kullanıyor mu?)
                        if (kullanici.Email != txtEmail.Text.Trim())
                        {
                            bool emailKullaniliyorMu = db.Users.Any(u => u.Email == txtEmail.Text.Trim() && u.UserId != _userId.Value);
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
                    }
                    else
                    {
                        // Yeni kayıt
                        // Email kontrolü
                        bool emailVarMi = db.Users.Any(u => u.Email == txtEmail.Text.Trim());
                        if (emailVarMi)
                        {
                            MessageBox.Show("Bu email adresi zaten kayıtlı!",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            txtEmail.Focus();
                            return;
                        }

                        kullanici = new User();
                        db.Users.Add(kullanici);
                    }

                    // Verileri doldur
                    kullanici.UserName = txtKullaniciAdi.Text.Trim();
                    kullanici.Email = txtEmail.Text.Trim();
                    kullanici.Sifre = txtSifre.Text.Trim();
                    kullanici.Rol = cmbRol.SelectedItem.ToString();

                    db.SaveChanges();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kullanıcı kaydedilirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.PasswordChar = chkSifreGoster.Checked ? '\0' : '●';
        }

        // Email validasyonu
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