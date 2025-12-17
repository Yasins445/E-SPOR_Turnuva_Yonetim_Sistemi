using System;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormTurnuvaEkle : Form
    {
        private int? _turnuvaId = null;
        private bool _duzenlemeModu = false;

        // Yeni turnuva eklemek için constructor
        public FormTurnuvaEkle()
        {
            InitializeComponent();
            _duzenlemeModu = false;
            lblBaslik.Text = "Yeni Turnuva Ekle";
            this.Text = "Yeni Turnuva Ekle";
        }

        // Mevcut turnuvayı düzenlemek için constructor
        public FormTurnuvaEkle(int turnuvaId)
        {
            InitializeComponent();
            _turnuvaId = turnuvaId;
            _duzenlemeModu = true;
            lblBaslik.Text = "Turnuva Düzenle";
            this.Text = "Turnuva Düzenle";
        }

        private void FormTurnuvaEkle_Load(object sender, EventArgs e)
        {
            // Eşleşme türü combobox'ını varsayılan seçili yap
            if (cmbEslesmeTuru.Items.Count > 0)
            {
                cmbEslesmeTuru.SelectedIndex = 0;
            }

            // Düzenleme modunda ise verileri yükle
            if (_duzenlemeModu && _turnuvaId.HasValue)
            {
                LoadTurnuvaData();
            }
        }

        private void LoadTurnuvaData()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var turnuva = db.Turnuvalars.Find(_turnuvaId.Value);

                    if (turnuva != null)
                    {
                        txtTurnuvaAdi.Text = turnuva.TurnuvaAdi;

                        if (turnuva.BaslangicTarihi.HasValue)
                            dtpBaslangic.Value = turnuva.BaslangicTarihi.Value.ToDateTime(TimeOnly.MinValue);

                        if (turnuva.BitisTarihi.HasValue)
                            dtpBitis.Value = turnuva.BitisTarihi.Value.ToDateTime(TimeOnly.MinValue);

                        numMaxTakim.Value = turnuva.MaxTakimSayisi;
                        numOdul.Value = turnuva.Odul ?? 0;

                        if (!string.IsNullOrEmpty(turnuva.EslesmeTuru))
                        {
                            int index = cmbEslesmeTuru.FindStringExact(turnuva.EslesmeTuru);
                            if (index != -1)
                                cmbEslesmeTuru.SelectedIndex = index;
                        }

                        txtAciklama.Text = turnuva.Aciklama ?? "";
                        chkAktif.Checked = turnuva.AktifMi ?? true;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Turnuva verileri yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Validasyon
            if (string.IsNullOrWhiteSpace(txtTurnuvaAdi.Text))
            {
                MessageBox.Show("Lütfen turnuva adını giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTurnuvaAdi.Focus();
                return;
            }

            if (dtpBitis.Value <= dtpBaslangic.Value)
            {
                MessageBox.Show("Bitiş tarihi, başlangıç tarihinden sonra olmalıdır!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                dtpBitis.Focus();
                return;
            }

            if (cmbEslesmeTuru.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen eşleşme türünü seçiniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbEslesmeTuru.Focus();
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    Turnuvalar turnuva;

                    if (_duzenlemeModu && _turnuvaId.HasValue)
                    {
                        // Güncelleme
                        turnuva = db.Turnuvalars.Find(_turnuvaId.Value);
                        if (turnuva == null)
                        {
                            MessageBox.Show("Turnuva bulunamadı!",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        // Yeni kayıt
                        turnuva = new Turnuvalar();
                        db.Turnuvalars.Add(turnuva);
                    }

                    // Verileri doldur
                    turnuva.TurnuvaAdi = txtTurnuvaAdi.Text.Trim();
                    turnuva.BaslangicTarihi = DateOnly.FromDateTime(dtpBaslangic.Value);
                    turnuva.BitisTarihi = DateOnly.FromDateTime(dtpBitis.Value);
                    turnuva.MaxTakimSayisi = (int)numMaxTakim.Value;
                    turnuva.Odul = numOdul.Value;
                    turnuva.EslesmeTuru = cmbEslesmeTuru.SelectedItem.ToString();
                    turnuva.Aciklama = txtAciklama.Text.Trim();
                    turnuva.AktifMi = chkAktif.Checked;

                    // AdminId'yi şu anki kullanıcıdan al
                    if (!_duzenlemeModu)
                    {
                        turnuva.AdminId = UserSession.CurrentUser?.UserId;
                    }

                    db.SaveChanges();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Turnuva kaydedilirken hata oluştu:\n{ex.Message}",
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
    }
}