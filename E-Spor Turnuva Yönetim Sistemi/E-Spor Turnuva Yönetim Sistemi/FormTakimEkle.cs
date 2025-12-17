using System;
using System.Linq;
using System.Windows.Forms;
using E_Spor_Turnuva_Yönetim_Sistemi.Models;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormTakimEkle : Form
    {
        private int? _takimId = null;
        private bool _duzenlemeModu = false;

        public FormTakimEkle()
        {
            InitializeComponent();
            _duzenlemeModu = false;
            lblBaslik.Text = "Yeni Takım Ekle";
            this.Text = "Yeni Takım Ekle";
        }

        public FormTakimEkle(int takimId)
        {
            InitializeComponent();
            _takimId = takimId;
            _duzenlemeModu = true;
            lblBaslik.Text = "Takım Düzenle";
            this.Text = "Takım Düzenle";
        }

        private void FormTakimEkle_Load(object sender, EventArgs e)
        {
            if (_duzenlemeModu && _takimId.HasValue)
            {
                LoadTakimData();
            }
        }

        private void LoadTakimData()
        {
            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    var takim = db.Takimlars.Find(_takimId!.Value);

                    if (takim != null)
                    {
                        txtTakimAdi.Text = takim.TakimAdi ?? "";

                        if (takim.KurulusTarihi.HasValue)
                            dtpKurulusTarihi.Value = takim.KurulusTarihi.Value.ToDateTime(TimeOnly.MinValue);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Takım verileri yüklenirken hata oluştu:\n{ex.Message}",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTakimAdi.Text))
            {
                MessageBox.Show("Lütfen takım adını giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtTakimAdi.Focus();
                return;
            }

            try
            {
                using (var db = new TurnuvaDbContext())
                {
                    Takimlar? takim = null;

                    if (_duzenlemeModu && _takimId.HasValue)
                    {
                        takim = db.Takimlars.Find(_takimId.Value);
                        if (takim == null)
                        {
                            MessageBox.Show("Takım bulunamadı!",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                        takim = new Takimlar();
                        db.Takimlars.Add(takim);
                    }

                    takim.TakimAdi = txtTakimAdi.Text.Trim();
                    takim.KurulusTarihi = DateOnly.FromDateTime(dtpKurulusTarihi.Value);

                    db.SaveChanges();

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Takım kaydedilirken hata oluştu:\n{ex.Message}",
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