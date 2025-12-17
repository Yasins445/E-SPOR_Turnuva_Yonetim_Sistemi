namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class UC_Ayarlar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            BaslikLabel = new Label();
            panelProfil = new Panel();
            btnProfilGuncelle = new Button();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtKullaniciAdi = new TextBox();
            lblKullaniciAdi = new Label();
            lblProfilBaslik = new Label();
            panelSifre = new Panel();
            chkYeniSifreGoster = new CheckBox();
            chkEskiSifreGoster = new CheckBox();
            btnSifreDegistir = new Button();
            txtYeniSifreTekrar = new TextBox();
            lblYeniSifreTekrar = new Label();
            txtYeniSifre = new TextBox();
            lblYeniSifre = new Label();
            txtEskiSifre = new TextBox();
            lblEskiSifre = new Label();
            lblSifreBaslik = new Label();
            panelBilgi = new Panel();
            lblSistemBilgi = new Label();
            lblKullaniciBilgi = new Label();
            lblRolBilgi = new Label();
            lblBilgiBaslik = new Label();
            lblOturumBilgi = new Label();
            panelProfil.SuspendLayout();
            panelSifre.SuspendLayout();
            panelBilgi.SuspendLayout();
            SuspendLayout();
            // 
            // BaslikLabel
            // 
            BaslikLabel.AutoSize = true;
            BaslikLabel.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            BaslikLabel.ForeColor = Color.White;
            BaslikLabel.Location = new Point(30, 20);
            BaslikLabel.Name = "BaslikLabel";
            BaslikLabel.Size = new Size(260, 54);
            BaslikLabel.TabIndex = 0;
            BaslikLabel.Text = "Ayarlar";
            // 
            // panelProfil
            // 
            panelProfil.BackColor = Color.FromArgb(45, 45, 45);
            panelProfil.Controls.Add(btnProfilGuncelle);
            panelProfil.Controls.Add(txtEmail);
            panelProfil.Controls.Add(lblEmail);
            panelProfil.Controls.Add(txtKullaniciAdi);
            panelProfil.Controls.Add(lblKullaniciAdi);
            panelProfil.Controls.Add(lblProfilBaslik);
            panelProfil.Location = new Point(30, 100);
            panelProfil.Name = "panelProfil";
            panelProfil.Size = new Size(500, 280);
            panelProfil.TabIndex = 1;
            // 
            // btnProfilGuncelle
            // 
            btnProfilGuncelle.BackColor = Color.FromArgb(46, 204, 113);
            btnProfilGuncelle.FlatAppearance.BorderSize = 0;
            btnProfilGuncelle.FlatStyle = FlatStyle.Flat;
            btnProfilGuncelle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnProfilGuncelle.ForeColor = Color.White;
            btnProfilGuncelle.Location = new Point(30, 210);
            btnProfilGuncelle.Name = "btnProfilGuncelle";
            btnProfilGuncelle.Size = new Size(200, 45);
            btnProfilGuncelle.TabIndex = 5;
            btnProfilGuncelle.Text = "💾 Güncelle";
            btnProfilGuncelle.UseVisualStyleBackColor = false;
            btnProfilGuncelle.Click += btnProfilGuncelle_Click;
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(190, 145);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(280, 32);
            txtEmail.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(30, 148);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.Location = new Point(190, 85);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(280, 32);
            txtKullaniciAdi.TabIndex = 2;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.White;
            lblKullaniciAdi.Location = new Point(30, 88);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(127, 25);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // lblProfilBaslik
            // 
            lblProfilBaslik.AutoSize = true;
            lblProfilBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblProfilBaslik.ForeColor = Color.FromArgb(142, 68, 173);
            lblProfilBaslik.Location = new Point(20, 20);
            lblProfilBaslik.Name = "lblProfilBaslik";
            lblProfilBaslik.Size = new Size(172, 32);
            lblProfilBaslik.TabIndex = 0;
            lblProfilBaslik.Text = "👤 Profil Bilgisi";
            // 
            // panelSifre
            // 
            panelSifre.BackColor = Color.FromArgb(45, 45, 45);
            panelSifre.Controls.Add(chkYeniSifreGoster);
            panelSifre.Controls.Add(chkEskiSifreGoster);
            panelSifre.Controls.Add(btnSifreDegistir);
            panelSifre.Controls.Add(txtYeniSifreTekrar);
            panelSifre.Controls.Add(lblYeniSifreTekrar);
            panelSifre.Controls.Add(txtYeniSifre);
            panelSifre.Controls.Add(lblYeniSifre);
            panelSifre.Controls.Add(txtEskiSifre);
            panelSifre.Controls.Add(lblEskiSifre);
            panelSifre.Controls.Add(lblSifreBaslik);
            panelSifre.Location = new Point(560, 100);
            panelSifre.Name = "panelSifre";
            panelSifre.Size = new Size(500, 400);
            panelSifre.TabIndex = 2;
            // 
            // chkYeniSifreGoster
            // 
            chkYeniSifreGoster.AutoSize = true;
            chkYeniSifreGoster.ForeColor = Color.LightGray;
            chkYeniSifreGoster.Location = new Point(190, 260);
            chkYeniSifreGoster.Name = "chkYeniSifreGoster";
            chkYeniSifreGoster.Size = new Size(163, 24);
            chkYeniSifreGoster.TabIndex = 9;
            chkYeniSifreGoster.Text = "Yeni Şifreyi Göster";
            chkYeniSifreGoster.UseVisualStyleBackColor = true;
            chkYeniSifreGoster.CheckedChanged += chkYeniSifreGoster_CheckedChanged;
            // 
            // chkEskiSifreGoster
            // 
            chkEskiSifreGoster.AutoSize = true;
            chkEskiSifreGoster.ForeColor = Color.LightGray;
            chkEskiSifreGoster.Location = new Point(190, 120);
            chkEskiSifreGoster.Name = "chkEskiSifreGoster";
            chkEskiSifreGoster.Size = new Size(160, 24);
            chkEskiSifreGoster.TabIndex = 8;
            chkEskiSifreGoster.Text = "Eski Şifreyi Göster";
            chkEskiSifreGoster.UseVisualStyleBackColor = true;
            chkEskiSifreGoster.CheckedChanged += chkEskiSifreGoster_CheckedChanged;
            // 
            // btnSifreDegistir
            // 
            btnSifreDegistir.BackColor = Color.FromArgb(243, 156, 18);
            btnSifreDegistir.FlatAppearance.BorderSize = 0;
            btnSifreDegistir.FlatStyle = FlatStyle.Flat;
            btnSifreDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSifreDegistir.ForeColor = Color.White;
            btnSifreDegistir.Location = new Point(30, 320);
            btnSifreDegistir.Name = "btnSifreDegistir";
            btnSifreDegistir.Size = new Size(200, 45);
            btnSifreDegistir.TabIndex = 7;
            btnSifreDegistir.Text = "🔒 Şifreyi Değiştir";
            btnSifreDegistir.UseVisualStyleBackColor = false;
            btnSifreDegistir.Click += btnSifreDegistir_Click;
            // 
            // txtYeniSifreTekrar
            // 
            txtYeniSifreTekrar.Font = new Font("Segoe UI", 11F);
            txtYeniSifreTekrar.Location = new Point(190, 220);
            txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
            txtYeniSifreTekrar.PasswordChar = '●';
            txtYeniSifreTekrar.Size = new Size(280, 32);
            txtYeniSifreTekrar.TabIndex = 6;
            // 
            // lblYeniSifreTekrar
            // 
            lblYeniSifreTekrar.AutoSize = true;
            lblYeniSifreTekrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblYeniSifreTekrar.ForeColor = Color.White;
            lblYeniSifreTekrar.Location = new Point(30, 223);
            lblYeniSifreTekrar.Name = "lblYeniSifreTekrar";
            lblYeniSifreTekrar.Size = new Size(152, 25);
            lblYeniSifreTekrar.TabIndex = 5;
            lblYeniSifreTekrar.Text = "Yeni Şifre Tekrar:";
            // 
            // txtYeniSifre
            // 
            txtYeniSifre.Font = new Font("Segoe UI", 11F);
            txtYeniSifre.Location = new Point(190, 170);
            txtYeniSifre.Name = "txtYeniSifre";
            txtYeniSifre.PasswordChar = '●';
            txtYeniSifre.Size = new Size(280, 32);
            txtYeniSifre.TabIndex = 4;
            // 
            // lblYeniSifre
            // 
            lblYeniSifre.AutoSize = true;
            lblYeniSifre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblYeniSifre.ForeColor = Color.White;
            lblYeniSifre.Location = new Point(30, 173);
            lblYeniSifre.Name = "lblYeniSifre";
            lblYeniSifre.Size = new Size(103, 25);
            lblYeniSifre.TabIndex = 3;
            lblYeniSifre.Text = "Yeni Şifre:";
            // 
            // txtEskiSifre
            // 
            txtEskiSifre.Font = new Font("Segoe UI", 11F);
            txtEskiSifre.Location = new Point(190, 80);
            txtEskiSifre.Name = "txtEskiSifre";
            txtEskiSifre.PasswordChar = '●';
            txtEskiSifre.Size = new Size(280, 32);
            txtEskiSifre.TabIndex = 2;
            // 
            // lblEskiSifre
            // 
            lblEskiSifre.AutoSize = true;
            lblEskiSifre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEskiSifre.ForeColor = Color.White;
            lblEskiSifre.Location = new Point(30, 83);
            lblEskiSifre.Name = "lblEskiSifre";
            lblEskiSifre.Size = new Size(99, 25);
            lblEskiSifre.TabIndex = 1;
            lblEskiSifre.Text = "Eski Şifre:";
            // 
            // lblSifreBaslik
            // 
            lblSifreBaslik.AutoSize = true;
            lblSifreBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSifreBaslik.ForeColor = Color.FromArgb(243, 156, 18);
            lblSifreBaslik.Location = new Point(20, 20);
            lblSifreBaslik.Name = "lblSifreBaslik";
            lblSifreBaslik.Size = new Size(184, 32);
            lblSifreBaslik.TabIndex = 0;
            lblSifreBaslik.Text = "🔒 Şifre Değiştir";
            // 
            // panelBilgi
            // 
            panelBilgi.BackColor = Color.FromArgb(45, 45, 45);
            panelBilgi.Controls.Add(lblOturumBilgi);
            panelBilgi.Controls.Add(lblSistemBilgi);
            panelBilgi.Controls.Add(lblKullaniciBilgi);
            panelBilgi.Controls.Add(lblRolBilgi);
            panelBilgi.Controls.Add(lblBilgiBaslik);
            panelBilgi.Location = new Point(30, 410);
            panelBilgi.Name = "panelBilgi";
            panelBilgi.Size = new Size(500, 250);
            panelBilgi.TabIndex = 3;
            // 
            // lblSistemBilgi
            // 
            lblSistemBilgi.AutoSize = true;
            lblSistemBilgi.Font = new Font("Segoe UI", 10F);
            lblSistemBilgi.ForeColor = Color.LightGray;
            lblSistemBilgi.Location = new Point(30, 170);
            lblSistemBilgi.Name = "lblSistemBilgi";
            lblSistemBilgi.Size = new Size(198, 23);
            lblSistemBilgi.TabIndex = 4;
            lblSistemBilgi.Text = "📱 Versiyon: 1.0.0 (2024)";
            // 
            // lblKullaniciBilgi
            // 
            lblKullaniciBilgi.AutoSize = true;
            lblKullaniciBilgi.Font = new Font("Segoe UI", 10F);
            lblKullaniciBilgi.ForeColor = Color.LightGray;
            lblKullaniciBilgi.Location = new Point(30, 80);
            lblKullaniciBilgi.Name = "lblKullaniciBilgi";
            lblKullaniciBilgi.Size = new Size(178, 23);
            lblKullaniciBilgi.TabIndex = 3;
            lblKullaniciBilgi.Text = "👤 Kullanıcı: Bilinmiyor";
            // 
            // lblRolBilgi
            // 
            lblRolBilgi.AutoSize = true;
            lblRolBilgi.Font = new Font("Segoe UI", 10F);
            lblRolBilgi.ForeColor = Color.LightGray;
            lblRolBilgi.Location = new Point(30, 120);
            lblRolBilgi.Name = "lblRolBilgi";
            lblRolBilgi.Size = new Size(126, 23);
            lblRolBilgi.TabIndex = 2;
            lblRolBilgi.Text = "🎭 Rol: Oyuncu";
            // 
            // lblBilgiBaslik
            // 
            lblBilgiBaslik.AutoSize = true;
            lblBilgiBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBilgiBaslik.ForeColor = Color.FromArgb(52, 152, 219);
            lblBilgiBaslik.Location = new Point(20, 20);
            lblBilgiBaslik.Name = "lblBilgiBaslik";
            lblBilgiBaslik.Size = new Size(203, 32);
            lblBilgiBaslik.TabIndex = 0;
            lblBilgiBaslik.Text = "ℹ️ Sistem Bilgileri";
            // 
            // lblOturumBilgi
            // 
            lblOturumBilgi.AutoSize = true;
            lblOturumBilgi.Font = new Font("Segoe UI", 9F);
            lblOturumBilgi.ForeColor = Color.Gray;
            lblOturumBilgi.Location = new Point(30, 210);
            lblOturumBilgi.Name = "lblOturumBilgi";
            lblOturumBilgi.Size = new Size(216, 20);
            lblOturumBilgi.TabIndex = 5;
            lblOturumBilgi.Text = "🕐 Son Giriş: 18.11.2025 14:30";
            // 
            // UC_Ayarlar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            Controls.Add(panelBilgi);
            Controls.Add(panelSifre);
            Controls.Add(panelProfil);
            Controls.Add(BaslikLabel);
            Name = "UC_Ayarlar";
            Size = new Size(1660, 908);
            Load += UC_Ayarlar_Load;
            panelProfil.ResumeLayout(false);
            panelProfil.PerformLayout();
            panelSifre.ResumeLayout(false);
            panelSifre.PerformLayout();
            panelBilgi.ResumeLayout(false);
            panelBilgi.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label BaslikLabel;
        private Panel panelProfil;
        private Label lblProfilBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private TextBox txtEmail;
        private Label lblEmail;
        private Button btnProfilGuncelle;
        private Panel panelSifre;
        private Label lblSifreBaslik;
        private Label lblEskiSifre;
        private TextBox txtEskiSifre;
        private TextBox txtYeniSifre;
        private Label lblYeniSifre;
        private TextBox txtYeniSifreTekrar;
        private Label lblYeniSifreTekrar;
        private Button btnSifreDegistir;
        private CheckBox chkEskiSifreGoster;
        private CheckBox chkYeniSifreGoster;
        private Panel panelBilgi;
        private Label lblBilgiBaslik;
        private Label lblRolBilgi;
        private Label lblKullaniciBilgi;
        private Label lblSistemBilgi;
        private Label lblOturumBilgi;
    }
}