namespace E_Spor_Turnuva_Yönetim_Sistemi
{
    partial class FormTakimEkle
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
            lblTakimAdi = new Label();
            txtTakimAdi = new TextBox();
            lblKurulusTarihi = new Label();
            dtpKurulusTarihi = new DateTimePicker();
            btnKaydet = new Button();
            btnIptal = new Button();
            panel1 = new Panel();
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
            lblBaslik.Size = new Size(219, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yeni Takım Ekle";
            // 
            // lblTakimAdi
            // 
            lblTakimAdi.AutoSize = true;
            lblTakimAdi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTakimAdi.ForeColor = Color.White;
            lblTakimAdi.Location = new Point(30, 90);
            lblTakimAdi.Name = "lblTakimAdi";
            lblTakimAdi.Size = new Size(101, 25);
            lblTakimAdi.TabIndex = 1;
            lblTakimAdi.Text = "Takım Adı:";
            // 
            // txtTakimAdi
            // 
            txtTakimAdi.Font = new Font("Segoe UI", 11F);
            txtTakimAdi.Location = new Point(200, 87);
            txtTakimAdi.MaxLength = 100;
            txtTakimAdi.Name = "txtTakimAdi";
            txtTakimAdi.Size = new Size(300, 32);
            txtTakimAdi.TabIndex = 0;
            // 
            // lblKurulusTarihi
            // 
            lblKurulusTarihi.AutoSize = true;
            lblKurulusTarihi.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblKurulusTarihi.ForeColor = Color.White;
            lblKurulusTarihi.Location = new Point(30, 140);
            lblKurulusTarihi.Name = "lblKurulusTarihi";
            lblKurulusTarihi.Size = new Size(139, 25);
            lblKurulusTarihi.TabIndex = 3;
            lblKurulusTarihi.Text = "Kuruluş Tarihi:";
            // 
            // dtpKurulusTarihi
            // 
            dtpKurulusTarihi.Font = new Font("Segoe UI", 11F);
            dtpKurulusTarihi.Format = DateTimePickerFormat.Short;
            dtpKurulusTarihi.Location = new Point(200, 137);
            dtpKurulusTarihi.Name = "dtpKurulusTarihi";
            dtpKurulusTarihi.Size = new Size(180, 32);
            dtpKurulusTarihi.TabIndex = 1;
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
            btnKaydet.Text = "💾 Kaydet";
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
            btnIptal.Text = "❌ İptal";
            btnIptal.UseVisualStyleBackColor = false;
            btnIptal.Click += btnIptal_Click;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(45, 45, 45);
            panel1.Controls.Add(btnKaydet);
            panel1.Controls.Add(btnIptal);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new Point(0, 240);
            panel1.Name = "panel1";
            panel1.Size = new Size(564, 81);
            panel1.TabIndex = 2;
            // 
            // FormTakimEkle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(29, 29, 29);
            ClientSize = new Size(564, 321);
            Controls.Add(panel1);
            Controls.Add(dtpKurulusTarihi);
            Controls.Add(lblKurulusTarihi);
            Controls.Add(txtTakimAdi);
            Controls.Add(lblTakimAdi);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTakimEkle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Takım Ekle/Düzenle";
            Load += FormTakimEkle_Load;
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private Label lblTakimAdi;
        private TextBox txtTakimAdi;
        private Label lblKurulusTarihi;
        private DateTimePicker dtpKurulusTarihi;
        private Button btnKaydet;
        private Button btnIptal;
        private Panel panel1;
    }
}