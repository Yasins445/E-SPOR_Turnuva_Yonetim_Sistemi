using System;
using System.Drawing;
using System.Windows.Forms;

namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    public partial class FormMain : Form
    {
        private Color menuNormal = ColorTranslator.FromHtml("#0B0A22");
        private Color menuHover = ColorTranslator.FromHtml("#3E0B4B");
        private Color menuActive = ColorTranslator.FromHtml("#8E44AD");
        private Button activeButton;

        public FormMain()
        {
            InitializeComponent();
            
            // İlk sayfayı yükle
            LoadPage(new UC_Anasayfa());
            ActivateButton(AnasayfaBtn);
        }

        private void ActivateButton(object sender)
        {
            if (sender != null)
            {
                // Önceki aktif butonu normale döndür
                if (activeButton != null)
                {
                    activeButton.BackColor = menuNormal;
                    activeButton.FlatAppearance.BorderSize = 0;
                }

                // Yeni butonu aktif yap
                activeButton = (Button)sender;
                activeButton.BackColor = menuActive;
                activeButton.FlatAppearance.BorderSize = 2;
                activeButton.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#BB86FC");
            }
        }

        private void MenuButton_MouseEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != activeButton && btn != CikisBtn)
            {
                btn.BackColor = menuHover;
                btn.FlatAppearance.BorderSize = 2;
                btn.FlatAppearance.BorderColor = ColorTranslator.FromHtml("#BB86FC");
            }
        }

        private void MenuButton_MouseLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn != activeButton && btn != CikisBtn)
            {
                btn.BackColor = menuNormal;
                btn.FlatAppearance.BorderSize = 0;
            }
        }

        private void LoadPage(UserControl page)
        {
            // Mevcut içeriği temizle
            PanelContent.Controls.Clear();
            
            // Yeni sayfayı ekle
            page.Dock = DockStyle.Fill;
            PanelContent.Controls.Add(page);
            page.BringToFront();
        }

        private void AnasayfaBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Anasayfa());
        }

        private void TurnuvaBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Turnuva());
        }

        private void TakimlarBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Takımlar());
        }

        private void KullaniciBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Kullanıcılar());
        }

        private void RaporlarBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Raporlar());
        }

        private void AyarlarBtn_Click(object sender, EventArgs e)
        {
            ActivateButton(sender);
            LoadPage(new UC_Ayarlar());
        }

        private void CikisBtn_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Uygulamadan çıkmak istediğinize emin misiniz?",
                "Çıkış",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void PanelContent_Paint(object sender, PaintEventArgs e)
        {
            
        }
    }
}