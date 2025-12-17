namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormKullaniciEkle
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            btnKaydet = new Button();
            btnIptal = new Button();
            panel1 = new Panel();
            chkSifreGoster = new CheckBox();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Location = new Point(30, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(285, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yeni Kullanıcı Ekle";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKullaniciAdi.ForeColor = Color.White;
            lblKullaniciAdi.Location = new Point(30, 90);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(127, 25);
            lblKullaniciAdi.TabIndex = 1;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Font = new Font("Segoe UI", 11F);
            txtKullaniciAdi.Location = new Point(200, 87);
            txtKullaniciAdi.MaxLength = 100;
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(300, 32);
            txtKullaniciAdi.TabIndex = 0;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblEmail.ForeColor = Color.White;
            lblEmail.Location = new Point(30, 140);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(64, 25);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 11F);
            txtEmail.Location = new Point(200, 137);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "ornek@email.com";
            txtEmail.Size = new Size(300, 32);
            txtEmail.TabIndex = 1;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSifre.ForeColor = Color.White;
            lblSifre.Location = new Point(30, 190);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(57, 25);
            lblSifre.TabIndex = 5;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.Font = new Font("Segoe UI", 11F);
            txtSifre.Location = new Point(200, 187);
            txtSifre.MaxLength = 100;
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '●';
            txtSifre.Size = new Size(300, 32);
            txtSifre.TabIndex = 2;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRol.ForeColor = Color.White;
            lblRol.Location = new Point(30, 270);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(43, 25);
            lblRol.TabIndex = 7;
            lblRol.Text = "Rol:";
            // 
            // cmbRol
            // 
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Font = new Font("Segoe UI", 11F);
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "Admin", "Oyuncu", "Kaptan" });
            cmbRol.Location = new Point(200, 267);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(200, 33);
            cmbRol.TabIndex = 4;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.FromArgb(46, 204, 113);
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(15, 15);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(150, 50);
            btnKaydet.TabIndex = 0;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnIptal
            // 
            btnIptal.BackColor = Color.FromArgb(231, 76, 60);
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.FlatStyle = FlatStyle.Flat;
            btnIptal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnIptal.ForeColor = Color.White;
            btnIptal.Location = new Point(185, 15);
            btnIptal.Name = "btnIptal";
            btnIptal.Size = new Size(150, 50);
            btnIptal.TabIndex = 1;
            btnIptal.Text = "İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(45, 45, 45);
            panel1.Controls.Add(btnKaydet);
            panel1.Controls.Add(btnIptal);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 360);
            panel1.Name = "panel1";
            panel1.Size = new Size(564, 81);
            panel1.TabIndex = 5;
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.LightGray;
            chkSifreGoster.Location = new Point(200, 230);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(117, 24);
            chkSifreGoster.TabIndex = 3;
            chkSifreGoster.Text = "Şifreyi Göster";
            chkSifreGoster.UseVisualStyleBackColor = true;
            chkSifreGoster.CheckedChanged += chkSifreGoster_CheckedChanged;
            // 
            // FormKullaniciEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(564, 441);
            Controls.Add(chkSifreGoster);
            Controls.Add(cmbRol);
            Controls.Add(lblRol);
            Controls.Add(txtSifre);
            Controls.Add(lblSifre);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtKullaniciAdi);
            Controls.Add(lblKullaniciAdi);
            Controls.Add(lblBaslik);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormKullaniciEkle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Kullanıcı Ekle/Düzenle";
            Load += FormKullaniciEkle_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button btnKaydet;
        private Button btnIptal;
        private Panel panel1;
        private CheckBox chkSifreGoster;
    }
}